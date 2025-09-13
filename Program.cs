using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_76
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            Console.WriteLine("please enter your name: ");
            name = Console.ReadLine();

            int age;
            Console.WriteLine("please enter your name: ");
            age = int.Parse(Console.ReadLine());

            Console.WriteLine($"welcome,{name}! you are {age} years old.");
        }
    }
}
