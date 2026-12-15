using AutoMapper;
using OneClickBusiness.VM;
using OneClickData.Models;


namespace OneClickBusiness.Auto_Mapper
{
    public class MyProfile : Profile
    {
        public MyProfile()
        {
            CreateMap<UnitVM,tbl_units >().ReverseMap();
            CreateMap<MenuVM, ItemsMenu>().ReverseMap();
            CreateMap<AdditionVM, Addition>().ReverseMap();

            CreateMap<AdditionParentsVM, Addition>().ReverseMap();

            CreateMap<tbl_categories, CategoryVM>()
    .ForMember(dest => dest.No,
        opt => opt.MapFrom(src => src.category_no))

    .ForMember(dest => dest.CategoryName,
        opt => opt.MapFrom(src => src.category_name))

    .ForMember(dest => dest.CategoryDescription,
        opt => opt.MapFrom(src => src.category_description))

    .ForMember(dest => dest.IsVisable,
        opt => opt.MapFrom(src => src.isVisable))

    .ForMember(dest => dest.IsAddition,
        opt => opt.MapFrom(src => src.Is_Additions))

    .ForMember(dest => dest.MenuId,
        opt => opt.MapFrom(src => src.MenuId))

    .ReverseMap();
            CreateMap<ComponentVM, tbl_component>().ReverseMap();
            CreateMap<ComponentCategoryVM, tbl_ComponentCategories>().ReverseMap();
            CreateMap<DeliveryDetailsVM, tbl_deliverymen>().ReverseMap();

        }
    }
}