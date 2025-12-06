using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fillarray_function
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter number:");
            int s = int.Parse(Console.ReadLine());
            int[] num = new int[s];
            fill(num);
            print(num);
            Console.ReadKey();
        }
        static Random rnd = new Random();
        //متد بازگشتی برای مقدار دهی ارایه
        static void fill(int[] arr, int index = 0)
        {
            if (index >= arr.Length)
                return;
            arr[index] = rnd.Next(1, 101);
            fill(arr, index + 1);
        }
        //متد بازگشتی چاپ ارایه
        static void print(int[] arr, int index = 0)
        {
            if (index >= arr.Length)
            {
                Console.WriteLine();
                return;
            }
            Console.Write(arr[index]+" ");
            print(arr, index + 1);

        }
    }
}
