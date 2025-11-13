using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions.notFoundExceptions
{
    public class NotFoundExceptions :Exception
    {
        public NotFoundExceptions(string Massage ) : base( Massage ) 
        {
            
        }
    }
}
