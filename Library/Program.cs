using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Library
{
    internal class Library
    {
        static Random rng = new Random();
        public static void pr<T>(T text)
        {
            Console.Write(text);
        }

        public static void print<T>(T text)
        {
            Console.WriteLine(text);
        }

        public static string strInput(string askUser)
        {
            Console.WriteLine(askUser);
            string output = Console.ReadLine();
            return output;
        }

        public static int intInput(string askUser)
        {
            string input = "";
            while (!Regex.IsMatch(input, @"\d"))
            {
                input = strInput(askUser);
            }
            return Convert.ToInt32(input);
        }

        public static bool boolInput(string askUser, string yes, string no)
        {
            string inp = "";
            while (!inp.Equals(yes) && !inp.Equals(no))
            {
                inp = strInput(askUser);
            }
            return inp.Equals(yes);
        }

        public static string outArray<T>(T[] arr)
        {
            string outp = "";
            if (arr.Length == 0) { return outp; }
            for (int i = 0; i < arr.Length - 1; i++)
            {
                outp = outp + (arr[i] + ", ");
            }
            return outp + (arr[arr.Length - 1]);
        }

        public static int getMax(int[] arr)
        {
            int indexM = 0;
            int max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] >= max)
                {
                    indexM = i;
                    max = arr[i];
                }
            }
            return indexM;
        }

        public static int getMaxRand(int[] arr)
        {
            int indexM = 0;
            int max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    indexM = i;
                    max = arr[i];
                }
                else if (arr[i] == max)
                {
                    indexM = (new int[] { i, indexM })[rng.Next(0, 2)];
                }
            }
            return indexM;
        }

        public static int getMaxFloat(float[] arr)
        {
            int indexM = 0;
            float max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    indexM = i;
                    max = arr[i];
                }
                else if (arr[i] == max)
                {
                    indexM = (new int[] { i, indexM })[rng.Next(0, 2)];
                }
            }
            return indexM;
        }



        public static int[] getMaxTie(int[] arr)
        {
            List<int> indexM = new List<int>();
            int max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == max)
                {
                    indexM.Add(i);
                }
                if (arr[i] > max)
                {
                    indexM.Clear();
                    indexM.Add(i);
                    max = arr[i];
                }
            }
            return indexM.ToArray();
        }
        public static int getMin(int[] arr)
        {
            int indexM = 0;
            int max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] <= max)
                {
                    indexM = i;
                    max = arr[i];
                }
            }
            return indexM;
        }


        public static int getTotal(int[] arr)
        {
            int tot = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                tot += arr[i];
            }
            return tot;
        }

        public static int choiceInput(string inp, string[] options)
        {
            List<string> opt = options.ToList();
            string choice = strInput(inp);
            while (!opt.Contains(choice))
            {
                print("That is not a valid answer");
                choice = strInput(inp);
            }
            return opt.IndexOf(choice);
        }

        public static int Mod(int A, int B)
        {
            int res = A % B;
            if (res >= 0) { return res; }
            return B + res;
        }


    }


}