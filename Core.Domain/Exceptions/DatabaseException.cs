using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Exceptions
{
    public class DatabaseException : Exception
    {
        public DatabaseException(string message, Exception ex) :base(message, ex) { }
    }
}
