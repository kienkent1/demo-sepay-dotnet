namespace demo_vnpay_dotnet.ExampleSePay
{
    public static class SePayExtension
    {
        public static string? GetSePayConfig(this IConfiguration configuration, string key)
        {
            return configuration?.GetSection("PaymentGateways:SePay")[key];
        }

    }
}
