using OperatorOverloading;

namespace OperatorOverloading
{
    class Position
    {
        int x, y;
        public static bool operator ==(Position left, Position right)
        {
            bool p;
            p = left.x == right.x && left.y == right.y ? true : false;
            return p;
        }
        public static bool operator !=(Position left, Position right)
        {
            bool p;
            p = left.x == right.x && left.y == right.y ? false : true;
            return p;
        }
    }

    class Vector3
    {
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public Vector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        // 重载 + 运算符
        public static Vector3 operator +(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        // 重载 - 运算符
        public static Vector3 operator -(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        // 重载 * 运算符（向量乘以标量）
        public static Vector3 operator *(Vector3 v, double scalar)
        {
            return new Vector3(v.X * scalar, v.Y * scalar, v.Z * scalar);
        }

        // 为了对称，也可以实现标量乘以向量（可选）
        public static Vector3 operator *(double scalar, Vector3 v)
        {
            return v * scalar; // 复用已有的实现
        }

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }
}

    internal class Program
    {
        static void Main(string[] args)
        {
            Position p1 = new Position();
            Position p2 = new Position();
            Console.WriteLine(p1 == p2);

        var v1 = new Vector3(1, 2, 3);
        var v2 = new Vector3(4, 5, 6);
        Console.WriteLine($"{v1} + {v2} = {v1 + v2}"); // (5, 7, 9)
        Console.WriteLine($"{v1} - {v2} = {v1 - v2}"); // (-3, -3, -3)
        Console.WriteLine($"{v1} * 2 = {v1 * 2}");     // (2, 4, 6)
        Console.WriteLine($"3 * {v1} = {3 * v1}");     // (3, 6, 9)
    }
}
