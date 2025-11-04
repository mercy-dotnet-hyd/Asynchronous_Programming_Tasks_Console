using System;
using System.IO;
using System.Numerics; 
using System.Threading.Tasks;
namespace Task5CPUboundasync
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string inputPath = "data.txt";
            string outputPath = "factorial_output.txt";
            await CreateSampleFileIfNotExistsAsync(inputPath);
            Console.WriteLine("Starting CPU-bound and IO-bound tasks...\n");
            var cpuTask = Task.Run(() => CalculateFactorial(5));
            var ioTask = ReadFileAsync(inputPath);
            await Task.WhenAll(cpuTask, ioTask);
            BigInteger factorialResult = cpuTask.Result;
            string fileContent = ioTask.Result;
            Console.WriteLine($"Factorial result: {factorialResult}");
            Console.WriteLine($"File content:\n{fileContent}");
            await WriteFileAsync(outputPath, factorialResult.ToString());
            Console.WriteLine($"\nFactorial result written to {outputPath}");
        }

        static BigInteger CalculateFactorial(int n)
        {
            BigInteger result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        static async Task<string> ReadFileAsync(string filePath)
        {
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var reader = new StreamReader(stream))
            {
                return await reader.ReadToEndAsync();
            }
        }

        static async Task WriteFileAsync(string filePath, string content)
        {
            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream))
            {
                await writer.WriteAsync(content);
            }
        }

        static async Task CreateSampleFileIfNotExistsAsync(string path)
        {
            if (!File.Exists(path))
            {
                using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream))
                {
                    await writer.WriteAsync("This is a sample file for Task 5.");
                }
                Console.WriteLine("Sample input file created.\n");
            }
        }
    }
}

