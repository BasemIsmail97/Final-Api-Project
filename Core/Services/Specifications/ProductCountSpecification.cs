using Domain.Entities.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class ProductCountSpecification : BaseSpecification<Product,int>
    {
        public ProductCountSpecification(ProductSpecificationParameters parameters) : base(p=>(!parameters.typeId.HasValue || p.TypeId==parameters.typeId)   && (!parameters.brandId.HasValue || p.BrandId == parameters.brandId) 
            && (string.IsNullOrEmpty(parameters.searchTerm )||p.Name.ToLower().Contains(parameters.searchTerm.ToLower())))
        {

            
        }

    }
}
