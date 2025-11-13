using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions.notFoundExceptions
{
    public sealed class UserNotFoundException : NotFoundExceptions
    {
        public UserNotFoundException(string userEmail):base($"User With Email {userEmail} not Found")
        {
            
        }
    }
}
