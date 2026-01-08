using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Student
        //classes
    {
        public string Name;
        public int Age;
        public void Hardworking()
        {
            Console.WriteLine(Name + "is hardworking");
        }
        public void Attendclasses()
        {
            Console.WriteLine(Name + "is attendclasses");
        }
        public void ShowDetails()
        {
            Console.WriteLine("Name:" + Name);
            Console.WriteLine("Age:" + Age);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Student S = new Student();
            S.Name = "Ali";
            S.Age = 18;


            S.Hardworking();
            S.Attendclasses();

        }
    }


}
