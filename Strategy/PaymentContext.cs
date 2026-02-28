namespace StrategyObserverApp.Strategy
{
    public class PaymentContext
    {
        private IPaymentStrategy? _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ProcessPayment(decimal amount)
        {
            if (_strategy == null)
            {
                Console.WriteLine("Стратегия оплаты не выбрана!");
                return;
            }

            _strategy.Pay(amount);
        }
    }
}