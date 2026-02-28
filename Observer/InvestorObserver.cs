namespace StrategyObserverApp.Observer
{
    public class InvestorObserver : IObserver
    {
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"[INVESTOR] Реакция на курс: {currency} -> {rate}");
        }
    }
}