using System;

class IntIndexerDemo
{
    private int[] numbers = new int[5];

    // Indexer with int type
    public int this[int index]
    {
        get { return numbers[index]; }
        set { numbers[index] = value; }
    }
}

class StringIndexerDemo
{
    private System.Collections.Generic.Dictionary<string, string> data =
        new System.Collections.Generic.Dictionary<string, string>();

    // Indexer with string type
    public string this[string key]
    {
        get
        {
            return data.ContainsKey(key) ? data[key] : "Key not found";
        }
        set
        {
            data[key] = value;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Demonstrate int type indexer
        IntIndexerDemo intDemo = new IntIndexerDemo();
        intDemo[0] = 10;
        intDemo[1] = 20;
        Console.WriteLine("Int Indexer:");
        Console.WriteLine("Value at index 0: " + intDemo[0]);
        Console.WriteLine("Value at index 1: " + intDemo[1]);

        // Demonstrate string type indexer
        StringIndexerDemo stringDemo = new StringIndexerDemo();
        stringDemo["Name"] = "Alice";
        stringDemo["Country"] = "Nepal";
        Console.WriteLine("\nString Indexer:");
        Console.WriteLine("Value for 'Name': " + stringDemo["Name"]);
        Console.WriteLine("Value for 'Country': " + stringDemo["Country"]);
        Console.WriteLine("Value for 'Age': " + stringDemo["Age"]); // Non-existent key
        Console.WriteLine("Lab: 1");
        Console.WriteLine("Name: Rohan Karmacharya");
        Console.WriteLine("Roll No: 15");
    }
}
