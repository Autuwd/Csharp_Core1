namespace AbstractClass
{
    abstract class Animal
    {
        public abstract void Cry();
    }

    class Person : Animal
    {
        public override void Cry()
        {
            Console.WriteLine("Hello");
        }
    }

    class Dog : Animal
    {
        public override void Cry()
        {
            Console.WriteLine("WoWoWo");
        }
    }

    class Cat : Animal
    {
        public override void Cry()
        {
            Console.WriteLine("MaoMaoMao");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person();
            person.Cry();
            Dog dog = new Dog();
            dog.Cry();
            Cat cat = new Cat();
            cat.Cry();
        }
    }
}
