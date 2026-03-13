namespace MemberVariable
{
    class Ticket
    {
        private readonly int _distance;      // 距离，只读，构造时赋值
        private readonly decimal _price;      // 价格，只读，根据距离计算得出

        /// <summary>
        /// 初始化 Ticket 对象，计算价格
        /// </summary>
        /// <param name="distance">行驶距离（公里），不能为负数</param>
        /// <exception cref="ArgumentException">当距离为负数时抛出</exception>
        public Ticket(int distance)
        {
            if (distance < 0)
                throw new ArgumentException("距离不能为负数", nameof(distance));

            _distance = distance;
            _price = CalculatePrice(distance);
        }

        /// <summary>
        /// 根据距离计算价格（1元/公里，按区间打折）
        /// </summary>
        private decimal CalculatePrice(int distance)
        {
            // 确定折扣率
            decimal discount = 1.0m; // 默认无折扣

            if (distance > 300)
                discount = 0.8m;      // 8折
            else if (distance > 200)
                discount = 0.9m;      // 9折
            else if (distance > 100)
                discount = 0.95m;     // 9.5折

            // 价格 = 距离 × 单价(1元) × 折扣
            return distance * 1.0m * discount;
        }

        /// <summary>
        /// 获取票的价格
        /// </summary>
        public decimal GetPrice()
        {
            return _price;
        }

        /// <summary>
        /// 显示票的信息，格式如：100公里100.00块钱
        /// </summary>
        public void Display()
        {
            // 价格保留两位小数输出
            Console.WriteLine($"{_distance}公里{_price:F2}块钱");
        }
    }

    class Person
    {
        int name;
        int age;

        public void Speak()
        {
            Console.WriteLine("speak");
        }
        public void Walk()
        {
            Console.WriteLine("walk");
        }
        public void Eat()
        {
            Console.WriteLine("eat");
        }
    }

    class Stdent
    {
        public void Learing()
        {

        }
        public void Eat()
        {
            Console.WriteLine("eat");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Person p = new Person();
            //p.Speak();
            Ticket t = new Ticket(250);
            t.Display();
        }
    }
}
