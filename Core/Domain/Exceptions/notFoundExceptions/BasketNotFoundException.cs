using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions.notFoundExceptions
{
    public sealed class BasketNotFoundException :NotFoundExceptions
    {
        public BasketNotFoundException(string id) : base($"Basket with Id : {id} Not Found")
        {
            
        }
    }
}
