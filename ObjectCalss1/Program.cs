namespace ObjectCalss1
{

    // 1. 玩家类
    public class Player
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public double DodgeRate { get; set; } // 闪避率，例如 0.2 表示 20%

        public void PrintInfo()
        {
            Console.WriteLine($"玩家{Name}，血量{Health}，攻击力{Attack}，防御力{Defense}，闪避率{DodgeRate:P0}");
        }
    }

    // 2. 怪物类
    public class Monster
    {
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Health { get; set; }
        public int SkillId { get; set; } // 技能ID（值类型）

        // 方法1：使用 MemberwiseClone 实现浅拷贝（适用于所有字段为值类型或不可变类型）
        public Monster ShallowCopy()
        {
            return (Monster)this.MemberwiseClone();
        }

        // 方法2：自定义深拷贝方法（如果需要处理引用类型字段，可在此扩展）
        public Monster DeepCopy()
        {
            Monster newMonster = new Monster();
            newMonster.Attack = this.Attack;
            newMonster.Defense = this.Defense;
            newMonster.Health = this.Health;
            newMonster.SkillId = this.SkillId;
            // 如果有引用类型字段，需要创建新对象复制
            return newMonster;
        }

        // 也可以使用拷贝构造函数
        public Monster(Monster other)
        {
            Attack = other.Attack;
            Defense = other.Defense;
            Health = other.Health;
            SkillId = other.SkillId;
        }

        // 无参构造函数（用于DeepCopy或拷贝构造函数）
        public Monster() { }

        public void PrintInfo()
        {
            Console.WriteLine($"怪物：攻击力={Attack}，防御力={Defense}，血量={Health}，技能ID={SkillId}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 测试玩家类
            Player player = new Player
            {
                Name = "勇者",
                Health = 100,
                Attack = 25,
                Defense = 10,
                DodgeRate = 0.15
            };
            player.PrintInfo();

            Console.WriteLine("\n--- 怪物复制测试 ---");

            // 创建怪物A
            Monster monsterA = new Monster
            {
                Attack = 50,
                Defense = 20,
                Health = 200,
                SkillId = 101
            };
            Console.WriteLine("怪物A：");
            monsterA.PrintInfo();

            // 使用MemberwiseClone复制怪物B
            Monster monsterB = monsterA.ShallowCopy();
            Console.WriteLine("\n复制后怪物B（与A相同）：");
            monsterB.PrintInfo();

            // 修改怪物B的属性
            monsterB.Attack = 99;
            monsterB.Health = 300;
            monsterB.SkillId = 202;
            Console.WriteLine("\n修改怪物B后：");
            Console.WriteLine("怪物A：");
            monsterA.PrintInfo();
            Console.WriteLine("怪物B：");
            monsterB.PrintInfo();

            // 使用拷贝构造函数复制怪物C
            Monster monsterC = new Monster(monsterA);
            Console.WriteLine("\n使用拷贝构造函数创建怪物C（与A相同）：");
            monsterC.PrintInfo();

            // 修改怪物C
            monsterC.Attack = 123;
            Console.WriteLine("\n修改怪物C后，A保持不变：");
            Console.WriteLine("怪物A：");
            monsterA.PrintInfo();
            Console.WriteLine("怪物C：");
            monsterC.PrintInfo();

            Console.ReadLine();
        }
    }
}
