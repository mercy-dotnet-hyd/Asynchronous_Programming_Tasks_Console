using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Asynchronous_File_Read_Write
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string inputPath = "input.txt";
            string outputPath = "output.txt";

            await CreateSampleFileIfNotExistsAsync(inputPath);
            await ProcessFileAsync(inputPath, outputPath);

            Console.WriteLine("File processed successfully!");
        }

        static async Task CreateSampleFileIfNotExistsAsync(string path)
        {
            if (!File.Exists(path))
            {
                using (var writer = new StreamWriter(path))
                {
                    await writer.WriteAsync("Hello, this is a sample text file!");
                }
                Console.WriteLine("Sample input file created.\n");
            }
        }

        static async Task ProcessFileAsync(string inputPath, string outputPath)
        {
            Console.WriteLine("Reading file asynchronously...");
            string data;
            using (var reader = new StreamReader(inputPath))
            {
                data = await reader.ReadToEndAsync();
            }

            Console.WriteLine("Processing data...");
            string processedData = data.ToUpper();

            Console.WriteLine("Writing processed data asynchronously...");
            using (var writer = new StreamWriter(outputPath))
            {
                await writer.WriteAsync(processedData);
            }
        }
    }
}
