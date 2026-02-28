namespace StrategyObserverApp.Observer
{
    public class MobileAppObserver : IObserver
    {
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"[APP] Push: {currency} = {rate}");
        }
    }
}