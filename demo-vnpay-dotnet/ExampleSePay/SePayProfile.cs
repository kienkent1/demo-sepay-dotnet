using AutoMapper;

namespace demo_vnpay_dotnet.ExampleSePay
{
    public class SePayProfile : Profile
    {
        public SePayProfile()
        {
            CreateMap<SePayDto, SePayRequest>()
            .ForMember(
                source => source.Order_Amount,
                target => target.MapFrom(t => t.Order_Amount.ToString())
            )
            .ReverseMap();
        }
    }
}
