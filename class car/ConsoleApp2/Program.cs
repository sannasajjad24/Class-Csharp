using ConsoleApp2;
using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Car
    {
        public string Brand;
        public string Color;
        public int Speed;
         public void Start()
        {
            Console.WriteLine(Brand +"is starting....");
        }
         public void Stop()
        {
            Console.WriteLine(Brand + "has stopped.");
        }
        public void ShowDetails()
        {
            Console.WriteLine("Brand:" + Brand);
            Console.WriteLine("Color:" + Color);
            Console.WriteLine("Speed:" + Speed + "km/h");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Car c = new Car();
            c.Brand = "Toyota";
            c.Color = "Black";
            c.Speed = 120;

            c.Start();
            c.ShowDetails();
            c.Stop();

        }
    }
}

