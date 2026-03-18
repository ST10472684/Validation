using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Console;

namespace Validation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WriteLine("enter your name");
            string name = ReadLine();

            while (true)
            {
                if (string.IsNullOrEmpty(name))
                {
                    WriteLine("The filed name cannot be empty");
                    name= ReadLine();
                    continue;
                }

                if (name.Length<2)
                {
                    WriteLine("Name should be more then 2 characters long");
                    name= ReadLine();
                    continue;
                }

                if (!Regex.IsMatch(name, @"[a-zA-Z]+$"))
                {
                    WriteLine("Name should only contain alphabets");
                }
                continue;
            }
        }
    }
}
