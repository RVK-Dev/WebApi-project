using AutoMapper;
using DTO;
using Entity.Models;

namespace WebApi
{
    
    
        public sealed class UserMappingProfile : Profile
        {
            public UserMappingProfile()
            {
                CreateMap<User, UserResDTO>();
                CreateMap<UserReqDTO, User>();

                CreateMap<Product, ProductResDTO>()
               .ForCtorParam("CategoryName", options => options.MapFrom(src => src.Category.CategoryName));

                CreateMap<Category, CategoryDTO>();

                CreateMap<OrderItem,OrderItemDTO>().ReverseMap();

                CreateMap<Order,OrderResDTO>();
                CreateMap<OrderReqDTO, Order>();




            //CreateMap<User, UserResDTO>()
            //    .ForCtorParam(
            //        nameof(UserResDTO.Name),
            //        options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"));
        }
        }
    
}
