using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    public class CreditCardPayment : IPayment
    {
        public string ProcessPayment(decimal amount)
        {
            return $"Processing credit card payment of {amount} kr.";
        }
    }
}
