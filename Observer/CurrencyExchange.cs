using System.Collections.Generic;

namespace StrategyObserverApp.Observer
{
    public class CurrencyExchange : ISubject
    {
        private readonly List<IObserver> _observers = new();

        private string _currency = "USD";
        private decimal _rate;

        public void AddObserver(IObserver observer) => _observers.Add(observer);

        public void RemoveObserver(IObserver observer) => _observers.Remove(observer);

        public void NotifyObservers()
        {
            foreach (var o in _observers)
                o.Update(_currency, _rate);
        }

        public void SetRate(string currency, decimal rate)
        {
            _currency = currency;
            _rate = rate;
            NotifyObservers();
        }
    }
}