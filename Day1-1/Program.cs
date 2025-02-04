using System;
using System.IO;
namespace Day1_1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                using (StreamReader sr = new StreamReader("C:\\Users\\I319132\\RiderProjects\\AdventofCode2015\\Day1-1\\day1-1-input.txt"))
                {
                    int position = 0;
                    Char[] buffer;
                    buffer = sr.ReadLine().ToCharArray();
                    foreach (var bracket in buffer)
                    {
                        if (bracket == '(')
                        {
                            position++;
                        }
                        else if (bracket == ')')
                        {
                            position--;
                        }
                    }
                    Console.Write(position);
                }
            }
            catch (Exception e)
            {
                // Let the user know what went wrong.
                Console.WriteLine("The file could not be read:");
                Console.WriteLine(e.Message);
            }
        }
    }
}