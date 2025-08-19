namespace PaymentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IPayment> list =
                [
                new CreditCardPayment(),
                new PayPalPayment()
                ];

            foreach (IPayment payment in list )
            {
                Console.WriteLine(payment.ProcessPayment(50));
            }
        }
    }
}
