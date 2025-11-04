using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Download_Multiple_URLs_Concurrently
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var urls = new[]
            {
                "https://example.com",
                "https://dotnet.microsoft.com",
                "https://www.microsoft.com"
            };

            Console.WriteLine("Starting concurrent downloads...");

            using (HttpClient httpClient = new HttpClient())
            {
                var downloadTasks = urls.Select(url => DownloadAsync(httpClient, url));

                var results = await Task.WhenAll(downloadTasks);

                for (int i = 0; i < urls.Length; i++)
                {
                    Console.WriteLine($"{urls[i]} - Length: {results[i]} characters");
                }
            }

            Console.WriteLine("All downloads completed!");
        }

        static async Task<int> DownloadAsync(HttpClient httpClient, string url)
        {
            try
            {
                string content = await httpClient.GetStringAsync(url);
                return content.Length;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading {url}: {ex.Message}");
                return 0;
            }
        }
    }
}
