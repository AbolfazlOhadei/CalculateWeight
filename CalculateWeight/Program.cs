using System;

namespace CalculateWeight
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please Enter Mass (kg) : ");
            double mass = Convert.ToDouble(Console.ReadLine());

            double weight = mass * 9.8;
            Console.WriteLine("Weight : " + weight + " Newton : ");

            Console.ReadKey();
        }
    }
}
