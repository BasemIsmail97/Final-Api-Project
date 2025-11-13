using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.OrderModule
{
    public class OrderItemDto
    {
        public string ProductName { get; init; } = string.Empty;
        public int ProductId { get; init; }
        public string PictureUrl { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int Quantity { get; init; }
    }
}
