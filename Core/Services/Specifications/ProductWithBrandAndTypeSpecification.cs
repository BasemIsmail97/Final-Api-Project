using Domain.Entities.ProductModule;
using Shared;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecification :BaseSpecification<Product, int>
    {
        public ProductWithBrandAndTypeSpecification(ProductSpecificationParameters parameters)
            : base(p=>(!parameters.typeId.HasValue || p.TypeId==parameters.typeId)   && (!parameters.brandId.HasValue || p.BrandId == parameters.brandId) 
            && (string.IsNullOrEmpty(parameters.searchTerm )||p.Name.ToLower().Contains(parameters.searchTerm.ToLower())))

        {
            #region Including
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            #endregion
            #region Sorting
            switch (parameters.sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                        AddOrderByDescending(p => p.Name);
                    break;

                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                    default:
                    break;
            }
            #endregion
            #region Pagination

            ApplyPagination(parameters.PageIndex, parameters.PageSize);
            #endregion

        }
        public ProductWithBrandAndTypeSpecification(int id): base(p => p.Id == id)
        {
            #region Including
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            #endregion

        }
    }
}
