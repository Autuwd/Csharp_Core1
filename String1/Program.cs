namespace String1
{


    internal class Program
    {
        static void Main(string[] args)
        {
            //截取: Substring();
            //替换: Replace();


            string input = "1|2|3|4|5|6|7";
            string[] parts = input.Split('|');
            for (int i = 0; i < parts.Length; i++)
            {
                int num = int.Parse(parts[i]);
                parts[i] = (num + 1).ToString();
            }
            string result = string.Join("|", parts);
            Console.WriteLine(result);  // 输出：2|3|4|5|6|7|8




            //在 C# 中，string 是 System.String 的别名，int 是 System.Int32 的别名，short 是 System.Int16 的别名，long 是 System.Int64 的别名。

            //它们完全等价，没有功能上的区别，只是写法不同。通常使用小写关键字（如 string）声明变量，而大写形式（如 String）用于调用静态方法或作为类名。



            string str = null;          // 无堆分配
            str = "123";                // 分配字符串 "123"（可能从常量池获取，视为一次堆分配）
            string str2 = str;          // 引用同一对象，无新分配
            str2 = "321";               // 分配新字符串 "321"
            str2 += "123";              // 连接产生新字符串 "321123"，再次分配



            string string1 = "'h','e','l','l','o'";
            Topic_5(string1);
        }

        static void Topic_5(string string1)
        {
            
            for(int i= string1.Length - 1; i > 0 ; i--)
            {
                string1 = string.Format("{0}{1}", string1, string1[i]);
            }
            string1 =  string1.Substring(string1.Length / 2 - 1);
            Console.WriteLine(string1);
        }
    }
}
