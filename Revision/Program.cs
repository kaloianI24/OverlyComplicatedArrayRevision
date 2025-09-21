using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.InteropServices.Marshalling;

namespace Revision
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int fields;
            while (true)
            {
                Console.Write("How much items would you like to have: ");
                string input = Console.ReadLine();
                Console.WriteLine();
                if (int.TryParse(input, out fields ) && fields > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong input either you entered a number that is to big or you entered an character or a symbol or you left it null!\n");
                   
                }
            }

            
           
            object[] mixed = new object[fields];

            for (int i = 0; i < fields; i++)
            {
                Console.Write($"Entered item {i+1}:" );
                string input = Console.ReadLine();
                Console.WriteLine();
                if  (int.TryParse(input, out int number))
                {
                   
                    mixed[i] = number;
                }

                else
                {
                    
                    mixed[i] = input;
                }

            }

            foreach(object item in mixed)
            {
                Console.WriteLine($"You saved: {item}");
            }




        }
    }
}