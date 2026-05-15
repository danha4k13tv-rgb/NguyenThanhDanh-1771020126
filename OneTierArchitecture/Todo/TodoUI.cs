using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo
{
    public class TodoUI
    {
        private readonly TodoService _service = new();
        public void ShowTodo()
        {
            Console.WriteLine("===Danh sách công việc===");
            foreach(var item in _service.GetAllTodo())
            {
                Console.WriteLine(item.ToString());
            }
        }
        public void ShowMenu()
        {
            Console.WriteLine("1. Them moi cong viec");
            Console.WriteLine("2. Danh dau cong viec");
            Console.WriteLine("3. Sua cong viec");
            Console.WriteLine("4. Xoa cong viec");
            Console.WriteLine("0. Thoat");
        }
        public void Add()
        {
            Console.WriteLine("Nhap noi dung cong viec");
            string input = Console.ReadLine();
            _service.AddTodo(input);
        }
        public void Delete()
        {
            Console.WriteLine("Nhap Id muon xoa: ");
            int id = int.Parse(Console.ReadLine());
            _service.RemoveTodo(id);
        }
        public void Toggle()
        {
            Console.WriteLine("Nhap Id muon danh dau: ");
            int id = int.Parse(Console.ReadLine());
            _service.ToggleTodo(id);
        }
        public void Update()
        {
            Console.WriteLine("Nhap id muon sua: ");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap noi dung moi: ");
            string title = Console.ReadLine();
            _service.UpdateTodo(id, title);
        }
        public void Run()
        {
            while(true)
            {
                Console.Clear();
                ShowTodo();
                ShowMenu();
                string choice = Console.ReadLine();
                switch (choice)
                {
                    default:
                        Console.WriteLine("Lua chon khong hop le");
                        break;
                }
            }
            Console.WriteLine("Nhan nut bat ky de tiep tuc");
            Console.ReadLine();
        }
    }
}
