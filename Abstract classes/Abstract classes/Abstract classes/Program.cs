//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

Dog dog1 = new();
dog1.name = "Zain";
dog1.age = 3;
dog1.Eat();
dog1.bark();
dog1.Sleep();

Cat cat1 = new();
cat1.name = "Danish";
cat1.age = 2;
cat1.Eat();
cat1.Meow();
cat1.Sleep();

abstract class Animal
{
    public String name;
    public int age;
    public void Eat()
    {
        Console.WriteLine($"{name} is eating");
    }
    public virtual void Sleep() { }
}

class Dog : Animal
{
    public string breed;
    public void bark()
    {
        Console.WriteLine($"{name} is barking");
    }
    public override void Sleep()
    {
        Console.WriteLine($"{name} is sleeping");
    }
}

class Cat : Animal
{
    public string color;
    public void Meow()
    {
        Console.WriteLine($"{name} is meowing");
    }
    public override void Sleep()
    {
        Console.WriteLine($"{name} is sleeping");
    }
}