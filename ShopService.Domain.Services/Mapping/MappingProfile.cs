using AutoMapper;
using ShopService.Data.Entities;
using ShopService.Data.Entities.Enum;
using ShopService.Domain.Services.Dtos;

namespace ShopService.Domain.Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UserResponceDto, User>().ReverseMap();
            CreateMap<ShortUserDto, User>().ReverseMap();
            CreateMap<ProductResponceDto, Product>().ReverseMap();
            CreateMap<PurchaseResponceDto, Purchase>().ReverseMap();
            CreateMap<UserPurchaseResponceDto,Purchase>().ReverseMap();
            CreateMap<IGrouping<Category, PurchaseItem>, ProductCategoryDto>()
                .ForMember(x => x.Category, opt => opt.MapFrom(src => src.Key))
                .ForMember(x => x.Amount, opt => opt.MapFrom(src => src.Sum(x => x.Amount)));
        }
    }
}
