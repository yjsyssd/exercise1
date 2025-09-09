using System;

namespace LibrarySystem
{
    class Program
    {
        static void Main()
        {
            LibraryManager library = new LibraryManager();

            // 添加中国近代小说到目录
            library.AddItem(new Novel(1, "呐喊", "鲁迅"));
            library.AddItem(new Novel(2, "骆驼祥子", "老舍"));
            library.AddItem(new Novel(3, "家", "巴金"));
            library.AddItem(new Novel(4, "围城", "钱钟书"));
            library.AddItem(new Novel(5, "边城", "沈从文"));
            
            // 添加中国杂志
            library.AddItem(new Magazine(6, "人民文学", 2023));
            library.AddItem(new Magazine(7, "收获", 2023));
            library.AddItem(new Magazine(8, "当代", 2023));
            
            // 添加中国教科书
            library.AddItem(new TextBook(9, "中国现代文学史", "高等教育出版社"));
            library.AddItem(new TextBook(10, "中国近代史", "人民教育出版社"));

            // 创建和注册会员
            Member alice = new Member("张三");
            Member bob = new Member("李四");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            // 显示目录
            library.ShowCatalog();

            // 张三借阅书籍
            Console.WriteLine("\n张三借阅书籍:");
            Console.WriteLine(alice.BorrowItem(library.FindItemById(1))); // 呐喊
            Console.WriteLine(alice.BorrowItem(library.FindItemById(2))); // 骆驼祥子
            Console.WriteLine(alice.BorrowItem(library.FindItemById(9))); // 中国现代文学史

            // 尝试借阅第四本书
            Console.WriteLine(alice.BorrowItem(library.FindItemById(3))); // 家

            // 归还一本书
            Console.WriteLine("\n归还书籍:");
            Console.WriteLine(alice.ReturnItem(library.FindItemById(1))); // 归还《呐喊》

            // 显示借阅的书籍
            Console.WriteLine("\n张三借阅的书籍:");
            foreach (var item in alice.GetBorrowedItems()) Console.WriteLine($"- {item.GetDetails()}");
            
            // 李四借阅书籍
            Console.WriteLine("\n李四借阅书籍:");
            Console.WriteLine(bob.BorrowItem(library.FindItemById(4))); // 围城
            Console.WriteLine(bob.BorrowItem(library.FindItemById(5))); // 边城
            
            // 显示李四借阅的书籍
            Console.WriteLine("\n李四借阅的书籍:");
            foreach (var item in bob.GetBorrowedItems()) Console.WriteLine($"- {item.GetDetails()}");
        }
    }
}