using System;
using System.IO;
using System.Linq;

namespace Aoc2015Day6
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            bool[,] aa = new bool[1000, 1000];
            for (int i = 0; i <= 999; i++)
            {
                for (int j = 0; j <= 999; j++)
                {
                    aa[i, j] = false;
                }
            }
            string nextLine = "";
            StreamReader sr = new StreamReader("C:\\Users\\I319132\\RiderProjects\\Aoc2015Day6\\input.txt");
            while (!sr.EndOfStream)
            {
                nextLine = sr.ReadLine();
                if (nextLine.StartsWith("turn"))
                {
                    string[] ss1 = nextLine.Split(' ');
                    if (ss1[1]=="on")
                    {
                        String[] ss2 = ss1[2].Split(',');
                        String[] ss3 = ss1[4].Split(',');
                        int.TryParse(ss2[0], out int X1);
                        int.TryParse(ss3[0], out int X2);
                        int.TryParse(ss2[1], out int Y1);
                        int.TryParse(ss3[1], out int Y2);
                        changeBox(aa,X1,X2,Y1,Y2,"on");
                    }
                    else if (ss1[1]=="off")
                    {
                        String[] ss2 = ss1[2].Split(',');
                        String[] ss3 = ss1[4].Split(',');
                        int.TryParse(ss2[0], out int X1);
                        int.TryParse(ss3[0], out int X2);
                        int.TryParse(ss2[1], out int Y1);
                        int.TryParse(ss3[1], out int Y2);
                        changeBox(aa,X1,X2,Y1,Y2,"off");
                    }
                }
                else if (nextLine.StartsWith("toggle"))
                {
                    string[] ss1 = nextLine.Split(' ');
                    String[] ss2 = ss1[1].Split(',');
                        String[] ss3 = ss1[3].Split(',');
                        int.TryParse(ss2[0], out int X1);
                        int.TryParse(ss3[0], out int X2);
                        int.TryParse(ss2[1], out int Y1);
                        int.TryParse(ss3[1], out int Y2);
                        changeBox(aa, X1, X2, Y1, Y2, "toggle");
                }
                Console.WriteLine(nextLine);
            }

            displayGrid(aa);
        }
        
        public static bool[,] changeBox(bool[,] aa,int x1, int x2,int y1, int y2, string ss1)
        {
            for (int i = y1; i <= y2; i++)
            {
                if (ss1 == "on")
                {
                    aa = changeLineOn(aa,i,x1,x2);
                }
                else if (ss1 == "off")
                {
                    aa = changeLineOff(aa, i, x1, x2);
                }
                else if (ss1 == "toggle")
                {
                    aa = toggleLine(aa, i, x1, x2);
                }
            }
            return aa;
        }

        public static bool[,] changeLineOn(bool[,] aa,int y, int x1, int x2)
        {
            for (int i = x1; i <= x2; i++)
            {
                aa[i, y] = true;
            }

            return aa;
        }
        
        public static bool[,] changeLineOff(bool[,] aa,int y, int x1, int x2)
        {
            for (int i = x1; i <= x2; i++)
            {
                aa[i,y] = false;
            }

            return aa;
        }

        public static bool[,] toggleLine(bool[,] aa, int y, int x1, int x2)
        {
            for (int i = x1; i <= x2; i++)
            {
                aa[i, y] = aa[i, y] ^= true;
            }

            return aa;
        }
        public static void displayGrid(bool[,] aa)
        {
            int count = 0;
            for (int i = 0; i <= 999; i++)
            {
                for (int j = 0; j <= 999; j++)
                {
                    if(aa[i,j]==true){Console.Write("1");
                        count++;
                    }
                    else if(aa[i,j]==false){Console.Write("0");}
                }
                Console.WriteLine();
            }
            Console.WriteLine(count);
        }
    }
}