using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.OrderModule
{
    public class ProductInOrederItem
    {
        public ProductInOrederItem(string productName, int productId, string pictureUrl)
        {
            ProductName = productName;
            ProductId = productId;
            PictureUrl = pictureUrl;
        }
        public ProductInOrederItem()
        {
            

        }

        public string ProductName { get; set; } = string.Empty;
        public int ProductId { get; set; } 
        public string PictureUrl { get; set; } = string.Empty ; 
        
    }
}
