using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perform_Long_Running_Operation_Without_Blocking_UI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting long-running operation...");

            Task longRunningTask = ProcessDataAsync();

            Console.WriteLine("You can still type something while processing...");
            Console.WriteLine("Type 'exit' to quit:");

            string input;
            while ((input = Console.ReadLine())?.ToLower() != "exit")
            {
                Console.WriteLine($"You typed: {input}");
            }

            await longRunningTask;

            Console.WriteLine("Long-running operation completed!");
        }

        static async Task ProcessDataAsync()
        {
            for (int i = 1; i <= 10; i++)
            {
                await Task.Delay(500); 
                Console.WriteLine($"Processed item {i}");
            }
        }
    }
}

