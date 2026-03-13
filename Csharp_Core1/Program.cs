namespace Csharp_Core1
{
    class GameObject
    {

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            GameObject A = new GameObject();
            GameObject B = A;
            B = null;
            Console.WriteLine(A == B);
        }
    }



}
