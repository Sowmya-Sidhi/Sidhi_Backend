using AutoMapper;
using SidhiApi.Models;
using SidhiApi.DTOs.Category;

namespace SidhiApi.Mappings
{
    //Profile is Class Provided by the AutoMapper 
    public class CategoryMappingProfile : Profile
    {
        public CategoryMappingProfile() {
            // Model → DTO (Response)
            CreateMap<Category, CategoryDto>();

            // DTO → Model (Used for updates, not for create)
            CreateMap<CategoryDto, Category>();

            // Create request → Model (for adding new category)
            CreateMap<CreateCategoryDto, Category>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            // MongoDB will generate it


        }
    }
}
