namespace InterfaceTest
{
    // ==================== 题目一：登记 ====================
    public interface IRegistrable
    {
        void Register();
    }

    public class Person : IRegistrable
    {
        public string Name { get; set; }
        public void Register()
        {
            Console.WriteLine($"{Name} 去派出所登记。");
        }
    }
 
    public class Car : IRegistrable
    {
        public string Model { get; set; }
        public void Register()
        {
            Console.WriteLine($"{Model} 去车管所登记。");
        }
    }

    public class House : IRegistrable
    {
        public string Address { get; set; }
        public void Register()
        {
            Console.WriteLine($"{Address} 去房管局登记。");
        }
    }

    // ==================== 题目二：鸟与直升机 ====================
    public interface IFlyable
    {
        void Fly();
    }

    public interface ISwimmable
    {
        void Swim();
    }

    public interface IWalkable
    {
        void Walk();
    }

    public abstract class Bird
    {
        public string Name { get; set; }
    }

    public class Sparrow : Bird, IFlyable, IWalkable
    {
        public void Fly() => Console.WriteLine($"{Name} 麻雀在飞。");
        public void Walk() => Console.WriteLine($"{Name} 麻雀在走。");
    }

    public class Ostrich : Bird, IWalkable
    {
        public void Walk() => Console.WriteLine($"{Name} 鸵鸟在走。");
    }

    public class Penguin : Bird, ISwimmable, IWalkable
    {
        public void Swim() => Console.WriteLine($"{Name} 企鹅在游泳。");
        public void Walk() => Console.WriteLine($"{Name} 企鹅在走。");
    }

    public class Parrot : Bird, IFlyable, IWalkable
    {
        public void Fly() => Console.WriteLine($"{Name} 鹦鹉在飞。");
        public void Walk() => Console.WriteLine($"{Name} 鹦鹉在走。");
    }

    public class Swan : Bird, IFlyable, ISwimmable, IWalkable
    {
        public void Fly() => Console.WriteLine($"{Name} 天鹅在飞。");
        public void Swim() => Console.WriteLine($"{Name} 天鹅在游泳。");
        public void Walk() => Console.WriteLine($"{Name} 天鹅在走。");
    }

    public class Helicopter : IFlyable
    {
        public string Model { get; set; }
        public void Fly() => Console.WriteLine($"{Model} 直升机在飞。");
    }

    // ==================== 题目三：USB设备与电脑 ====================
    public interface IUSB
    {
        void Read();
        void Write();
    }

    public abstract class StorageDevice
    {
        public string Name { get; set; }
    }

    public class MobileHardDisk : StorageDevice, IUSB
    {
        public void Read() => Console.WriteLine($"{Name} 移动硬盘读取数据。");
        public void Write() => Console.WriteLine($"{Name} 移动硬盘写入数据。");
    }

    public class UDisk : StorageDevice, IUSB
    {
        public void Read() => Console.WriteLine($"{Name} U盘读取数据。");
        public void Write() => Console.WriteLine($"{Name} U盘写入数据。");
    }

    public class MP3Player : IUSB
    {
        public string Name { get; set; }
        public void Read() => Console.WriteLine($"{Name} MP3读取数据。");
        public void Write() => Console.WriteLine($"{Name} MP3写入数据。");
        public void PlayMusic() => Console.WriteLine($"{Name} 播放音乐。");
    }

    public class Computer
    {
        public string Name { get; set; }
        public IUSB USBPort { get; set; }

        public void TransferData()
        {
            if (USBPort != null)
            {
                Console.WriteLine($"电脑 {Name} 开始通过USB传输数据：");
                USBPort.Read();
                USBPort.Write();
            }
            else
            {
                Console.WriteLine("没有插入USB设备。");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== 题目一：登记 =====");
            Person person = new Person { Name = "张三" };
            Car car = new Car { Model = "宝马X5" };
            House house = new House { Address = "北京长安街1号" };

            person.Register();
            car.Register();
            house.Register();

            Console.WriteLine("\n===== 题目二：鸟与直升机 =====");
            Sparrow sparrow = new Sparrow { Name = "小麻雀" };
            Ostrich ostrich = new Ostrich { Name = "大鸵鸟" };
            Penguin penguin = new Penguin { Name = "帝企鹅" };
            Parrot parrot = new Parrot { Name = "金刚鹦鹉" };
            Swan swan = new Swan { Name = "白天鹅" };
            Helicopter helicopter = new Helicopter { Model = "阿帕奇" };

            sparrow.Fly();
            sparrow.Walk();
            ostrich.Walk();
            penguin.Swim();
            penguin.Walk();
            parrot.Fly();
            parrot.Walk();
            swan.Fly();
            swan.Swim();
            swan.Walk();
            helicopter.Fly();

            Console.WriteLine("\n===== 题目三：USB设备与电脑 =====");
            Computer computer = new Computer { Name = "联想小新" };

            // 插入移动硬盘
            MobileHardDisk hd = new MobileHardDisk { Name = "西部数据" };
            computer.USBPort = hd;
            computer.TransferData();

            // 插入U盘
            UDisk udisk = new UDisk { Name = "金士顿" };
            computer.USBPort = udisk;
            computer.TransferData();

            // 插入MP3
            MP3Player mp3 = new MP3Player { Name = "iPod" };
            computer.USBPort = mp3;
            computer.TransferData();
            mp3.PlayMusic(); // MP3特有方法

            Console.ReadLine();
        }
    }
}
