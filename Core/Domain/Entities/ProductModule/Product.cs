using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductModule
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string PictureUrl { get; set; } = null!;
        #region ProductBrand
        public int BrandId { get; set; }
        public ProductBrand ProductBrand { get; set; } = null!;
        #endregion
        #region ProductType

        public int TypeId { get; set; }
        public ProductType ProductType { get; set; } = null!;
        #endregion
    }
}
