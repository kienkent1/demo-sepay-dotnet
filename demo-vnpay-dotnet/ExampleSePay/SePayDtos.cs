using System.Text.Json.Serialization;

namespace demo_vnpay_dotnet.ExampleSePay
{
    public class SePayDto
    {
        [JsonPropertyName("order_amount")]
        public decimal Order_Amount { get; set; }

        [JsonPropertyName("order_description")]
        public string Order_Description { get; set; }

        [JsonPropertyName("order_invoice_number")]
        public string Order_Invoice_Number { get; set; }

        [JsonPropertyName("payment_method")]
        public string? Payment_Method { get; set; }

        [JsonPropertyName("customer_id")]
        public string? Customer_Id { get; set; }

        [JsonPropertyName("success_url")]
        public string? Success_Url { get; set; }

        [JsonPropertyName("error_url")]
        public string? Error_Url { get; set; }

        [JsonPropertyName("cancel_url")]
        public string? Cancel_Url { get; set; }
    }

    public class SePayRequest
    {
        [JsonPropertyName("merchant")]
        public string Merchant { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "VND";

        [JsonPropertyName("order_amount")]
        public string Order_Amount { get; set; }

        [JsonPropertyName("operation")]
        public string Operation { get; set; } = "PURCHASE"; // or VERIFY

        [JsonPropertyName("order_description")]
        public string Order_Description { get; set; }

        [JsonPropertyName("order_invoice_number")]
        public string Order_Invoice_Number { get; set; }

        [JsonPropertyName("payment_method")]
        public string? Payment_Method { get; set; } // (CARD, BANK_TRANSFER, NAPAS_BANK_TRANSFER)

        [JsonPropertyName("customer_id")]
        public string? Customer_Id { get; set; }

        [JsonPropertyName("success_url")]
        public string? Success_Url { get; set; }

        [JsonPropertyName("error_url")]
        public string? Error_Url { get; set; }

        [JsonPropertyName("cancel_url")]
        public string? Cancel_Url { get; set; }

        [JsonPropertyName("signature")]
        public string Signature { get; set; }
    }

    public class SePayResponse { }
}
