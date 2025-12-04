using AutoMapper;
using SidhiApi.DTOs;
using SidhiApi.DTOs.Product;
using SidhiApi.Models;

namespace SidhiApi.Mappings
{
    public class ProductMappingProfile:Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>();

        }

    }
}
