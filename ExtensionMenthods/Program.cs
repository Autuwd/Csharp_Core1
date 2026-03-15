using System.Reflection.Metadata;

namespace ExtensionMenthods
{
    static class Test
    {
        public static int Square1(this  int value, int x)
        {
            return x * x;
        }

        public static void GoDied(this Player player)
        {
            Console.WriteLine("GoDied");
        }
    }

    class Player
    {
        public String name;
        public int hp;
        public int atk;
        public int def;

        public void Atk()
        {

        }
        public void Move()
        {

        }
    }




    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int i = 4;
            Console.WriteLine(i.Square1(i));

            Player player = new Player();
            player.GoDied();
        }
    }
}
