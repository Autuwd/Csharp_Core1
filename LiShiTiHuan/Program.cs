namespace LiShiTiHuan
{
    public abstract class Monster
    {
        public abstract void Attack();
    }

    public class Boss : Monster
    {
        override public void  Attack()
        {
            Console.WriteLine("skill");
        }
    }

    public class Goblin : Monster
    {
        override public void Attack()
        {
            Console.WriteLine("atk");
        }
    }


    public enum WeaponType
    {
        Dagger,
        Pistol,
        Shotgun,
        SubmachineGun
    }

    public class Player
    {
        public WeaponType CurrentWeapon { get; private set; }

        public Player()
        {
            CurrentWeapon = WeaponType.Dagger; // 默认匕首
        }

        // 拾取武器方法
        public void PickUpWeapon(WeaponType newWeapon)
        {
            CurrentWeapon = newWeapon;
            Console.WriteLine($"玩家拾取了 {newWeapon}，当前武器已替换。");
        }

        // 可选：攻击方法展示
        public void Attack()
        {
            Console.WriteLine($"玩家使用 {CurrentWeapon} 进行攻击！");
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            //Random rand = new Random();
            //Monster[] monsters = new Monster[10];
            ////里氏替换
            //for (int i = 0; i < monsters.Length; i++)
            //{
            //    // 随机生成0或1，0表示Boss，1表示Goblin
            //    if (rand.Next(2) == 0)
            //        monsters[i] = new Boss();
            //    else
            //        monsters[i] = new Goblin();
            //}

            //foreach (var monster in monsters)
            //{
            //    monster.Attack(); // 多态调用
            //}



            Player player = new Player();
            player.Attack(); // 默认匕首

            player.PickUpWeapon(WeaponType.Pistol);
            player.Attack();

            player.PickUpWeapon(WeaponType.Shotgun);
            player.Attack();
        }
    }
}
