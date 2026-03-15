namespace StaticVariable
{
    /// <summary>
    /// 提供常用数学计算的静态工具类
    /// </summary>
    public static class MathUtilities
    {
        /// <summary>
        /// 计算圆的面积
        /// </summary>
        /// <param name="radius">半径（必须为非负数）</param>
        /// <returns>圆的面积</returns>
        /// <exception cref="ArgumentException">当半径为负数时抛出</exception>
        public static double CircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("半径不能为负数", nameof(radius));
            return Math.PI * radius * radius;
        }

        /// <summary>
        /// 计算圆的周长
        /// </summary>
        /// <param name="radius">半径（必须为非负数）</param>
        /// <returns>圆的周长</returns>
        /// <exception cref="ArgumentException">当半径为负数时抛出</exception>
        public static double CirclePerimeter(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("半径不能为负数", nameof(radius));
            return 2 * Math.PI * radius;
        }

        /// <summary>
        /// 计算矩形的面积
        /// </summary>
        /// <param name="length">长度（必须为非负数）</param>
        /// <param name="width">宽度（必须为非负数）</param>
        /// <returns>矩形的面积</returns>
        /// <exception cref="ArgumentException">当长度或宽度为负数时抛出</exception>
        public static double RectangleArea(double length, double width)
        {
            if (length < 0 || width < 0)
                throw new ArgumentException("长度和宽度不能为负数");
            return length * width;
        }

        /// <summary>
        /// 计算矩形的周长
        /// </summary>
        /// <param name="length">长度（必须为非负数）</param>
        /// <param name="width">宽度（必须为非负数）</param>
        /// <returns>矩形的周长</returns>
        /// <exception cref="ArgumentException">当长度或宽度为负数时抛出</exception>
        public static double RectanglePerimeter(double length, double width)
        {
            if (length < 0 || width < 0)
                throw new ArgumentException("长度和宽度不能为负数");
            return 2 * (length + width);
        }

        /// <summary>
        /// 计算一个数的绝对值（支持 double 类型）
        /// </summary>
        /// <param name="number">输入数值</param>
        /// <returns>非负绝对值</returns>
        public static double AbsoluteValue(double number)
        {
            return number >= 0 ? number : -number;
        }

        /// <summary>
        /// 计算一个整数的绝对值（重载，支持 int 类型）
        /// </summary>
        public static int AbsoluteValue(int number)
        {
            return number >= 0 ? number : -number;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            double area = MathUtilities.CircleArea(5.0);          // 78.5398...
            double peri = MathUtilities.CirclePerimeter(3.0);     // 18.8496...
            double rectArea = MathUtilities.RectangleArea(4, 5);  // 20
            int abs = MathUtilities.AbsoluteValue(-10);           // 10
            Console.WriteLine(area);
            Console.WriteLine(peri);
            Console.WriteLine(rectArea);
            Console.WriteLine(abs);
        }
    }
}
