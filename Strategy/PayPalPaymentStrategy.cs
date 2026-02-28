namespace StrategyObserverApp.Strategy
{
    public class PayPalPaymentStrategy : IPaymentStrategy
    {
        private readonly string _email;

        public PayPalPaymentStrategy(string email)
        {
            _email = email;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} ₸ через PayPal: {_email}");
        }
    }
}