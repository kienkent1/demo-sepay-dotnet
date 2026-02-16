using AutoMapper;
using System.Security.Cryptography;
using System.Text;

namespace demo_vnpay_dotnet.ExampleSePay
{
    public class SePayServices(
    ILogger<SePayServices> logger,
    IMapper map,
    IConfiguration config
) : ISePayServices
    {
        private readonly string Merchant_Id =
            config.GetSePayConfig("MerchantId") ?? throw new InvalidDataException();
        private readonly string SecretKey =
            config.GetSePayConfig("SecretKey") ?? throw new InvalidDataException();

        private readonly string BaseUrl =
            config.GetSePayConfig("BaseUrl") ?? throw new InvalidDataException();

        public async Task<object?> CreateSePayPayment(SePayDto dto, CancellationToken ct = default)
        {
            var request = map.Map<SePayRequest>(dto);
            request.Merchant = Merchant_Id;
            var hashData = SignFields(request, SecretKey);
            request.Signature = hashData;
            //var client = factory.CreateClient(HttpClientNames.NoRedirect);

            FormUrlEncodedContent content = new FormUrlEncodedContent(ToDictSePay(request, true));
            var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = true };
            using var client = new HttpClient(handler);

            client.DefaultRequestHeaders.ExpectContinue = false;

            var res = await client.PostAsync(
                $"{BaseUrl}/v1/checkout/init",
                content,
                cancellationToken: ct
            );
            if ((int)res.StatusCode >= 300 && (int)res.StatusCode < 400)
            {
                var redirectUrl = res.Headers.Location?.ToString();

                return redirectUrl;
            }

            var errorContent = await res.Content.ReadAsStringAsync(ct);
            logger.LogWarning($"Error or Unexpected Status: {res.StatusCode} - {errorContent}");

            return errorContent;
        }

        private static List<KeyValuePair<string, string>> ToDictSePay(
            SePayRequest dto,
            bool isCleanField = false
        )
        {
            var fields = new List<KeyValuePair<string, string>>
        {
            new("operation", dto.Operation),
            new("order_invoice_number", dto.Order_Invoice_Number),
            new("order_amount", dto.Order_Amount),
            new("currency", dto.Currency),
            new("order_description", dto.Order_Description),
            new("payment_method", dto.Payment_Method),
            new("customer_id", dto.Customer_Id),
            new("success_url", dto.Success_Url),
            new("error_url", dto.Error_Url),
            new("cancel_url", dto.Cancel_Url),
            new("merchant", dto.Merchant),
            new("signature", dto.Signature),
        };
            if (!isCleanField)
                return fields;
            else
            {
                fields.RemoveAll(field => string.IsNullOrEmpty(field.Value));
                return fields;
            }
        }

        public static string SignFields(SePayRequest dto, string secretKey)
        {
            var fields = ToDictSePay(dto);

            var allowedKeys = new HashSet<string>
        {
            "merchant",
            "env",
            "operation",
            "payment_method",
            "order_amount",
            "currency",
            "order_invoice_number",
            "order_description",
            "customer_id",
            "agreement_id",
            "agreement_name",
            "agreement_type",
            "agreement_payment_frequency",
            "agreement_amount_per_payment",
            "success_url",
            "error_url",
            "cancel_url",
            "order_id",
        };

            var signedParts = new List<string>();

            foreach (var field in fields)
            {
                if (allowedKeys.Contains(field.Key))
                {
                    var value = field.Value ?? null;
                    if (value == null)
                    {
                        continue;
                    }
                    signedParts.Add($"{field.Key}={value}");
                }
            }

            string dataToSign = string.Join(",", signedParts);
            return HmacSHA256Base64(dataToSign, secretKey);
        }

        private static string HmacSHA256Base64(string inputData, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashValue = hmac.ComputeHash(inputBytes);
                return Convert.ToBase64String(hashValue);
            }
        }
    }
}
