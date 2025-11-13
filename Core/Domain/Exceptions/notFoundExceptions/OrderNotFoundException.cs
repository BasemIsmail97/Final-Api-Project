using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions.notFoundExceptions
{
    public class OrderNotFoundException(Guid id) :NotFoundExceptions($"The Order with id {id} Not Found")
    {
    }
}
