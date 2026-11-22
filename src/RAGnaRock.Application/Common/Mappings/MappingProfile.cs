using AutoMapper;
using RAGnaRock.Application.Categories;
using RAGnaRock.Application.Products;
using RAGnaRock.Application.Products.Commands;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDto>()
            .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count));

        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category!.Name));

        CreateMap<CreateProductCommand, Product>();
        CreateMap<UpdateProductCommand, Product>();
    }
}
