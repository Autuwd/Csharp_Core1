namespace ConstructorInExtends
{
    class Laborer
    {
        public string laborerClass;
        public string workThing;
        
        public Laborer()
        {
            Console.WriteLine("work");
        }
    }

    public class Programmer
    {
        public Programmer()
        {
            Console.WriteLine("ProgrammerWork");
        }
    }

    public class Engineer
    {
        public Engineer()
        {
            Console.WriteLine("EngineerWork");
        }
    }

    public class Artist
    {
        public Artist()
        {
            Console.WriteLine("ArtistWork");
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            Programmer programmer = new Programmer();
            Engineer engineer = new Engineer();
            Artist artist = new Artist();

        }
    }
}
