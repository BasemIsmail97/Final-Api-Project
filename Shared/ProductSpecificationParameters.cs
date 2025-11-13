using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductSpecificationParameters
    {
        private const int maxPageSize = 10;
        private const int _defultPageSize = 5;
        public int ? brandId { get; set; }
        public int? typeId { get; set; }
        public string? Search { get; set; }
        public string? searchTerm { get; set; }

        public ProductSortingOptions sort { get; set; }
        private int _pageSize = _defultPageSize;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > maxPageSize) ? maxPageSize : value;
        }
        public int PageIndex { get; set; } = 1;

    }
}
