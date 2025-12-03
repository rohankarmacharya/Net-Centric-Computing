using System;
namespace Dynamic_polymorphism
{
    class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Animal make a sounnd");
        }
    }

    class Dog: Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Dog Barks");
        }
    }
    class Cat: Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Cat meows");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal myAnimal;

            myAnimal = new Dog();
            myAnimal.Speak();

            myAnimal = new Cat();
            myAnimal.Speak();
        }
    }
}