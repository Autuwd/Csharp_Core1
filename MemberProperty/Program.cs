namespace MemberProperty
{
    public class Student
    {
        // 私有字段
        private string _name;
        private string _gender;
        private int _age;
        private int _csharpScore;
        private int _unityScore;

        // 姓名属性（无特殊验证，但不可为空或空白，可根据需要添加）
        //public string Name
        //{
        //    get { return _name; }
        //    set
        //    {
        //        if (string.IsNullOrWhiteSpace(value))
        //            throw new ArgumentException("姓名不能为空");
        //        _name = value;
        //    }
        //}

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("姓名不能为空");
                {

                }
                _name = value;
            }
        }

        // 性别属性：只能是“男”或“女”
        //public string Gender
        //{
        //    get { return _gender; }
        //    set
        //    {
        //        if (value != "男" && value != "女")
        //            throw new ArgumentException("性别必须是“男”或“女”");
        //        _gender = value;
        //    }
        //}

        public string Gender
        {
            get { return _gender; }
            set
            {
                if (value != "男" && value != "女")
                    throw new ArgumentException("性别必须是“男”或“女”");
                _gender = value;
            }
        }

        // 年龄属性：必须在0~150之间
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0 || value > 150)
                    throw new ArgumentException("年龄必须在0到150之间");
                _age = value;
            }
        }

        // CSharp成绩属性：必须在0~100之间
        public int CSharpScore
        {
            get { return _csharpScore; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("CSharp成绩必须在0到100之间");
                _csharpScore = value;
            }
        }

        // Unity成绩属性：必须在0~100之间
        public int UnityScore
        {
            get { return _unityScore; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Unity成绩必须在0到100之间");
                _unityScore = value;
            }
        }

        // 打招呼方法
        public void Greet()
        {
            string genderText = (Gender == "男") ? "男同学" : "女同学";
            Console.WriteLine($"大家好，我叫{Name}，今年{Age}岁，是一名{genderText}。");
        }

        // 计算总分和平均分并显示
        public void ShowScores()
        {
            int total = CSharpScore + UnityScore;
            double average = total / 2.0; // 平均分可能带小数
            Console.WriteLine($"总分为：{total}，平均分为：{average:F2}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
