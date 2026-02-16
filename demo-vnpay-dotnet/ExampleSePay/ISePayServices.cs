namespace demo_vnpay_dotnet.ExampleSePay
{
    public interface ISePayServices
    {
        Task<object?> CreateSePayPayment(SePayDto dto, CancellationToken ct = default);

    }
}
