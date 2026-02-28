namespace StrategyObserverApp.Observer
{
    public interface IObserver
    {
        void Update(string currency, decimal rate);
    }
}