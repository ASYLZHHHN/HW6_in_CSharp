namespace StrategyObserverApp.Observer
{
    public class BankObserver : IObserver
    {
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"[BANK] Курс обновлен: {currency} = {rate}");
        }
    }
}