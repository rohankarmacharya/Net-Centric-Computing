using System;
abstract class Animal
{
    public abstract void MakeSound(); //abstract method
    
    public void Sleep()
    {
        Console.WriteLine("Sleeping...");
    }

    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Dog myDog = new Dog();
            myDog.MakeSound();
            myDog.Sleep();
        }
    }
}