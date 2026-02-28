namespace StrategyObserverApp.Strategy
{
    public class CryptoPaymentStrategy : IPaymentStrategy
    {
        private readonly string _wallet;

        public CryptoPaymentStrategy(string wallet)
        {
            _wallet = wallet;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} ₸ криптовалютой. Кошелек: {_wallet}");
        }
    }
}