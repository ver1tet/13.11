using System;

//1
class Task1
{
    public static void Run()
    {
        Action showTime = () =>
            Console.WriteLine(DateTime.Now.ToLongTimeString());

        Action showDate = () =>
            Console.WriteLine(DateTime.Now.ToShortDateString());

        Action showDay = () =>
            Console.WriteLine(DateTime.Now.DayOfWeek);

        Func<double, double, double> triangleArea =
            (a, h) => 0.5 * a * h;

        Func<double, double, double> rectangleArea =
            (a, b) => a * b;

        showTime();
        showDate();
        showDay();

        Console.WriteLine(triangleArea(5, 4));
        Console.WriteLine(rectangleArea(6, 3));
    }
}

public record CardOwner(string FullName);

//2
public class CreditCard
{
    public string CardNumber { get; }
    public CardOwner Owner { get; }
    public DateTime ExpiryDate { get; }
    private int Pin;
    public decimal CreditLimit { get; }
    public decimal Balance { get; private set; }

    public event Action<decimal>? MoneyAdded;
    public event Action<decimal>? MoneySpent;
    public event Action? CreditStarted;
    public event Action<decimal>? TargetReached;
    public event Action? PinChanged;

    public CreditCard(string number, CardOwner owner, DateTime expiry,
                      int pin, decimal limit, decimal balance)
    {
        CardNumber = number;
        Owner = owner;
        ExpiryDate = expiry;
        Pin = pin;
        CreditLimit = limit;
        Balance = balance;
    }

    public void AddMoney(decimal amount)
    {
        Balance += amount;
        MoneyAdded?.Invoke(amount);
    }

    public void SpendMoney(decimal amount)
    {
        Balance -= amount;
        MoneySpent?.Invoke(amount);
        if (Balance < 0) CreditStarted?.Invoke();
    }

    public void ChangePin(int newPin)
    {
        Pin = newPin;
        PinChanged?.Invoke();
    }

    public void CheckTarget(decimal target)
    {
        if (Balance >= target)
            TargetReached?.Invoke(target);
    }
}


public static class CreditCardExtensions
{
    public static bool IsExpired(this CreditCard card)
    {
        return DateTime.Now > card.ExpiryDate;
    }
}

class Program
{
    static void Main()
    {
        Task1.Run();

        var owner = new CardOwner("Ivan Petrenko");
        var card = new CreditCard(
            "1111 2222 3333 4444",
            owner,
            new DateTime(2027, 12, 31),
            1234,
            5000,
            1000
        );

        card.MoneyAdded += a => Console.WriteLine(a);
        card.MoneySpent += a => Console.WriteLine(a);
        card.CreditStarted += () => Console.WriteLine("Credit");
        card.TargetReached += t => Console.WriteLine(t);
        card.PinChanged += () => Console.WriteLine("PIN");

        card.AddMoney(500);
        card.SpendMoney(2000);
        card.ChangePin(4321);
        card.CheckTarget(1000);

        Console.WriteLine(card.IsExpired());
    }
}
