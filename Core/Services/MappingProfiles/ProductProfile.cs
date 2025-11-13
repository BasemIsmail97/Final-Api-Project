using Domain.Entities.ProductModule;
using Shared.Dtos.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class ProductProfile : AutoMapper.Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductType, TypeResultDto>();
            CreateMap<ProductBrand,BrandResultDto>();
            CreateMap<Product, ProductResultDto>()
                .ForMember(dest => dest.BrandName, options => options.MapFrom(scr => scr.ProductBrand.Name))
                .ForMember(dest => dest.TypeName, options => options.MapFrom(scr => scr.ProductType.Name))
                .ForMember(dest=> dest.PictureUrl, options => options.MapFrom<PictureUrlResolver>());
        }
    }
}
