using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public abstract class NotFoundException : Exception
    {
        protected NotFoundException(string msg):base(msg)
        {
            
        }
    }

    public sealed class UserNotFoundException(string email)
    : NotFoundException($"No user With email {email} was found!");
}
