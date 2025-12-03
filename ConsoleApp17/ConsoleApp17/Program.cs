using System;

class Program
{
    // Delegate example
    public delegate void DisplayMessage(string message);

    // Multicast Delegate example
    public delegate void MulticastDelegateExample();

    // Event example
    public delegate void Notify(); // Delegate for the event
    public static event Notify OnNotify; // Event declaration

    static void Main(string[] args)
    {
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");

        // a) Delegate
        DisplayMessage delegateExample = Message;
        delegateExample("Hello from Delegate!");

        // b) Multicast Delegate
        MulticastDelegateExample multiDelegate = Method1;
        multiDelegate += Method2;
        multiDelegate(); // Invokes both Method1 and Method2

        // c) Func Delegate
        Func<int, int, int> add = (a, b) => a + b;
        Console.WriteLine($"Func Delegate Result: {add(5, 3)}");

        // d) Action Delegate
        Action<string> actionExample = Console.WriteLine;
        actionExample("Hello from Action Delegate!");

        // e) Anonymous Method
        DisplayMessage anonymousMethodExample = delegate (string msg)
        {
            Console.WriteLine($"Anonymous Method: {msg}");
        };
        anonymousMethodExample("Hello from Anonymous Method!");

        // f) Event
        OnNotify += EventHandler; // Subscribing to the event
        OnNotify?.Invoke();       // Raising the event
    }

    // Method for Delegate
    public static void Message(string message)
    {
        Console.WriteLine($"Delegate: {message}");
    }

    // Methods for Multicast Delegate
    public static void Method1()
    {
        Console.WriteLine("Multicast Delegate: Method1 called");
    }

    public static void Method2()
    {
        Console.WriteLine("Multicast Delegate: Method2 called");
    }

    // Method for Event
    public static void EventHandler()
    {
        Console.WriteLine("Event Triggered!");
    }
}
