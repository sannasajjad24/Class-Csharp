using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Book
        //class library book management
    {
        int BookId;
        string bookName;
        string author;
        double price;
        public void GetBookData()
        {
            Console.WriteLine("Enter book Id");
            Console.WriteLine("Enter book Name");
            Console.WriteLine("Enter author Name");
            Console.WriteLine("Enter book Price");
        }
        public void Showbookdata()
        {
            Console.WriteLine("BookId:" + BookId);
            Console.WriteLine("bookName:" + bookName);
            Console.WriteLine("author:" + author);
            Console.WriteLine("price:" + price);
        }
        class Program
        {
            static void Main()
            {
                Book b = new Book();
                b.BookId = 5678;
                b.bookName = "Chemistry";
                b.author = "Gulamabbas";
                b.price = 80.00;

                b.GetBookData();
                b.Showbookdata();
            }
        }
    }
}
