
//abstract class example
/*using System;
abstract class Animal
{
    public void Sleep()
    {
        Console.WriteLine("Sleeping...");
    }
}
class Dog:Animal
{
    public void MakeSound()
    {
        Console.WriteLine("Woof! Woof!");
    }
}
class Program
{
    static void Main()
    {
        Dog dog = new Dog();
        dog.MakeSound();
        dog.Sleep();
    }
}*/

//abstract method example
using System;

abstract class Animal
{
    // Abstract method (does not have a body)
    public abstract void MakeSound();

    // Regular method
    public void Sleep()
    {
        Console.WriteLine("Sleeping...");
    }
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Woof! Woof!");
    }
}

class Program
{
    static void Main()
    {
        Dog myDog = new Dog();
        myDog.MakeSound();
        myDog.Sleep();
    }
}