namespace Polymorphisms
{
    public class Duck
    {
        public virtual void Cry()
        {
            Console.WriteLine("GaGaGa");
        }
    }

    public class WoodDuck : Duck
    {
        public override void Cry()
        {
            Console.WriteLine("ZhiZhiZhi");
        }

    }

    public class RubberDuck : Duck
    {
        public override void Cry()
        {
            Console.WriteLine("JiJiJi");
        }

    }


    public class Staff
    {
        public virtual void ClockIn()
        {
            Console.WriteLine("9pm");
        }
    }

    public class Manager : Staff
    {
        public override void ClockIn()
        {
            Console.WriteLine("11pm");
        }
    }

    public class Programmer : Staff
    {
        public override void ClockIn()
        {
            Console.WriteLine("EveryTime");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Duck duck = new Duck();
            Duck duck1 = new WoodDuck();
            Duck duck2 = new RubberDuck();
            //Console.WriteLine(duck);
            //Console.WriteLine(duck1);
            //Console.WriteLine(duck2);
            duck.Cry();
            duck1.Cry();
            duck2.Cry();

            Staff staff = new Staff();
            Staff staff1 = new Manager();
            Staff staff2 = new Programmer();
            staff.ClockIn();
            staff1.ClockIn();
            staff2.ClockIn();

        }
    }
}
