using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Validators
{
    public class AccommodationValidator
    {
        public bool Success { get; private set; }
        public string Message { get; private set; }

        private AccommodationValidator()
        {
            this.Success = true;
            this.Message = string.Empty;
        }

        public AccommodationValidator(string message)
        {
            this.Success = false;
            this.Message = message;
        }

        public static AccommodationValidator Successful()
        {
            return new AccommodationValidator();
        }

        public static AccommodationValidator Failed(string message)
        {
            return new AccommodationValidator(message);
        }

        public override string ToString()
        {
            return $"Success: {this.Success} Message: {this.Message}";
        }
    }
}
