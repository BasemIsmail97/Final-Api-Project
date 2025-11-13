using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions.notFoundExceptions
{
    public class DeliveryMethodNotFoundException : NotFoundExceptions
    {
        public DeliveryMethodNotFoundException(int id ) : base($"Delivery Method with id : {id} Not Found")
        {
            
        }
    }
}
