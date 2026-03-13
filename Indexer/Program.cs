namespace Indexer
{
    public class IntArray
    {
        private List<int> _list;   // 内部存储使用 List<int>，自动处理动态扩容

        // 构造函数
        public IntArray()
        {
            _list = new List<int>();
        }

        // 可选：从现有数组初始化
        public IntArray(int[] initialArray)
        {
            _list = new List<int>(initialArray);
        }

        // 获取当前元素个数
        public int Count
        {
            get { return _list.Count; }
        }

        // 索引器：用于查（get）和改（set）
        public int this[int index]
        {
            get
            {
                // 检查索引范围
                if (index < 0 || index >= _list.Count)
                    throw new IndexOutOfRangeException("索引超出范围");
                return _list[index];
            }
            set
            {
                if (index < 0 || index >= _list.Count)
                    throw new IndexOutOfRangeException("索引超出范围");
                _list[index] = value;   // 修改指定位置的元素
            }
        }

        // 增：添加元素到末尾
        public void Add(int item)
        {
            _list.Add(item);
        }

        // 增：在指定位置插入元素
        public void Insert(int index, int item)
        {
            if (index < 0 || index > _list.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "索引超出范围");
            _list.Insert(index, item);
        }

        // 删：移除指定索引的元素
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _list.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "索引超出范围");
            _list.RemoveAt(index);
        }

        // 删：移除第一个匹配的指定元素（如果有）
        public bool Remove(int item)
        {
            return _list.Remove(item);
        }

        // 查：查找元素第一次出现的索引（-1表示未找到）
        public int IndexOf(int item)
        {
            return _list.IndexOf(item);
        }

        // 查：是否包含指定元素
        public bool Contains(int item)
        {
            return _list.Contains(item);
        }

        // 改：通过方法更新指定索引的值（与索引器功能重复，但作为方法提供）
        public void Update(int index, int newValue)
        {
            if (index < 0 || index >= _list.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "索引超出范围");
            _list[index] = newValue;
        }

        // 清空所有元素
        public void Clear()
        {
            _list.Clear();
        }

        // 可选：将内部数据转换为数组
        public int[] ToArray()
        {
            return _list.ToArray();
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            IntArray arr = new IntArray();

            // 增
            arr.Add(10);
            arr.Add(20);
            arr.Add(30);
            arr.Insert(1, 15);   // 在索引1插入15，现在数组为 [10, 15, 20, 30]

            // 查（通过索引器）
            Console.WriteLine(arr[2]);  // 输出 20

            // 改（通过索引器）
            arr[2] = 25;                // 将索引2的值改为25，数组变为 [10, 15, 25, 30]

            // 删
            arr.RemoveAt(0);            // 删除第一个元素，数组变为 [15, 25, 30]
            arr.Remove(25);             // 删除元素25，数组变为 [15, 30]

            // 显示所有元素
            for (int i = 0; i < arr.Count; i++)
            {
                Console.Write(arr[i] + " ");  // 输出 15 30
            }
        }
    }
}
