using System;
using System.Text;
using StrategyObserverApp.Strategy;
using StrategyObserverApp.Observer;

Console.OutputEncoding = Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n=== Module 06: Strategy & Observer ===");
    Console.WriteLine("1 - Strategy (Оплата)");
    Console.WriteLine("2 - Observer (Курсы валют)");
    Console.WriteLine("0 - Выход");
    Console.Write("Выбор: ");

    var cmd = Console.ReadLine();

    if (cmd == "0") break;

    if (cmd == "1")
    {
        var context = new PaymentContext();

        Console.WriteLine("\nВыберите способ оплаты:");
        Console.WriteLine("1 - Карта");
        Console.WriteLine("2 - PayPal");
        Console.WriteLine("3 - Криптовалюта");

        var choice = Console.ReadLine();

        Console.Write("Введите сумму: ");
        if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
        {
            Console.WriteLine("Некорректная сумма.");
            continue;
        }

        switch (choice)
        {
            case "1":
                Console.Write("Введите номер карты: ");
                context.SetStrategy(new CardPaymentStrategy(Console.ReadLine() ?? ""));
                break;

            case "2":
                Console.Write("Введите email: ");
                context.SetStrategy(new PayPalPaymentStrategy(Console.ReadLine() ?? ""));
                break;

            case "3":
                Console.Write("Введите кошелек: ");
                context.SetStrategy(new CryptoPaymentStrategy(Console.ReadLine() ?? ""));
                break;

            default:
                Console.WriteLine("Неверный выбор.");
                continue;
        }

        context.ProcessPayment(amount);
    }
    else if (cmd == "2")
    {
        var exchange = new CurrencyExchange();

        var bank = new BankObserver();
        var investor = new InvestorObserver();
        var app = new MobileAppObserver();

        exchange.AddObserver(bank);
        exchange.AddObserver(investor);
        exchange.AddObserver(app);

        Console.WriteLine("\nКурс USD -> 480.50");
        exchange.SetRate("USD", 480.50m);

        Console.WriteLine("\nУдаляем инвестора...");
        exchange.RemoveObserver(investor);

        Console.WriteLine("\nКурс EUR -> 510.20");
        exchange.SetRate("EUR", 510.20m);
    }
    else
    {
        Console.WriteLine("Неверная команда.");
    }
}