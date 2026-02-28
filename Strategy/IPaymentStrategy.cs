namespace StrategyObserverApp.Strategy
{
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }
}