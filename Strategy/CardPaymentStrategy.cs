namespace StrategyObserverApp.Strategy
{
    public class CardPaymentStrategy : IPaymentStrategy
    {
        private readonly string _cardNumber;

        public CardPaymentStrategy(string cardNumber)
        {
            _cardNumber = cardNumber;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} ₸ банковской картой: {_cardNumber}");
        }
    }
}