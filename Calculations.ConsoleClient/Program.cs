using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Calculations.ConsoleClient
{
    internal static class Program
    {
        /// <summary>
        /// Calculates the sum from 1 to n synchronously.
        /// The value of n is set by the user from the console.
        /// The user can change the boundary n during the calculation, which causes the calculation to be restarted,
        /// this should not crash the application.
        /// After receiving the result, be able to continue calculations without leaving the console.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public static async Task Main()
        {
            while (true)
            {
                Console.WriteLine("Enter a number or type 'end' to quit:");

                string? console_input = Console.ReadLine();
                if (console_input?.ToLower(CultureInfo.InvariantCulture) == "end")
                {
                    break;
                }

                if (int.TryParse(console_input, out int number))
                {
                    using CancellationTokenSource cancelToken = new CancellationTokenSource();
                    var progress = new Progress<(int, long)>(tuple =>
                    {
                        Console.WriteLine($"Element number - {tuple.Item1}, Partial Sum - {tuple.Item2}");
                    });

                    try
                    {
                        Task<long> calculationTask = Calculator.CalculateSumAsync(number, cancelToken.Token, progress);

                        Console.WriteLine("Calculating in progress...");
                        var pressedKey = Console.ReadKey(true);
                        if (pressedKey.Key == ConsoleKey.Escape)
                        {
                            await cancelToken.CancelAsync();
                            await calculationTask;
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        Console.WriteLine($"Operation cancelled");
                    }
                }
                else
                {
                    Console.WriteLine("Inappropriate data. Please enter a number.");
                }
            }

            Console.WriteLine("Bye");
        }
    }
}
