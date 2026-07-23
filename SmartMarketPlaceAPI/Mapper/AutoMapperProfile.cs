using AutoMapper;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Mapper
{
    public class AutoMapperProfile :Profile
    {
         public AutoMapperProfile()
        {
            CreateMap<Product , AddProductDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Category, AddCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Cart, CartDto>().ReverseMap();
            CreateMap<CartItem, CartItemDto>().ReverseMap();
            CreateMap<AddItemDto, CartItem>().ReverseMap();
            CreateMap<UpdateItemDto, CartItem>().ReverseMap();
            CreateMap<RemoveItemDto, CartItem>().ReverseMap();
            CreateMap<Order, OrderDto>().ForMember(dest => dest.Status,opt => opt.MapFrom(src => src.OrderStatus));
            CreateMap<Payment, PaymentDto>().ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.PaymentStatus));
            CreateMap<OrderItem, OrderItemDto>().ReverseMap();
            CreateMap<OrderStatus, OrderStatusDto>().ReverseMap();
            CreateMap<UpdateOrderStatusDto, OrderStatus>().ReverseMap();
            CreateMap<AddUserAddressDto, UserAddress>().ReverseMap();
            CreateMap<UserAddress, UserAddressDto>().ReverseMap();
            CreateMap<UserAddress,UpdateUserAddressDto>().ReverseMap();
            CreateMap<PaymentStatus, PaymentStatusDto>().ReverseMap();
        }
    }
}
