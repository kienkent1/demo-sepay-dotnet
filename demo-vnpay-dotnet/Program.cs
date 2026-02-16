using demo_vnpay_dotnet.ExampleSePay;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<ISePayServices, SePayServices>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapPost("test-sepay", async (context) =>
{
    var dto = await context.Request.ReadFromJsonAsync<SePayDto>();
    var sePayService = context.RequestServices.GetRequiredService<ISePayServices>();
    var res = await sePayService.CreateSePayPayment(dto);
    await context.Response.WriteAsJsonAsync(res);
});
app.Run();
