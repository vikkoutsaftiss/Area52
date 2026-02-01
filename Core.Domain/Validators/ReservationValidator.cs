using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Validators
{
    public class ReservationValidator<T>
    {
        public bool Success { get; private set; }
        public List<string> Messages { get; private set; }
        public T Value { get; private set; }


        private ReservationValidator(T value) 
        {
            this.Success = true;
            this.Value = value;
            Messages = new List<string>();
        }

        private ReservationValidator(List<string> messages)
        {
            this.Success = false;
            this.Value = default;
            Messages = messages;
        }

        public static ReservationValidator<T> Successful(T value)
        {
            return new ReservationValidator<T>(value);
        }

        public static ReservationValidator<T> Failed(List<string> messages)
        {
            return new ReservationValidator<T>(messages);
        }
        
    }
}
