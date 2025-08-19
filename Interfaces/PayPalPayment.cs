using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    public class PayPalPayment : IPayment
    {
        public string ProcessPayment(decimal amount)
        {
            return $"Processing PayPal payment of {amount} kr.";
        }
    }
}
