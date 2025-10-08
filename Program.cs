namespace ConsoleApp1 { }

namespace LeetCode_2651
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter ArrivalTime:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter DelayedTime:");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("The Time:");
            Console.WriteLine(FindDelayedArrivalTime(a, b));
        }

        // LeetCode 2651. Calculate Delayed Arrival Time
        static int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
        {
            // 處理
            int time = (arrivalTime + delayedTime) % 24;

            // 輸出
            return time;
        }
    }
}