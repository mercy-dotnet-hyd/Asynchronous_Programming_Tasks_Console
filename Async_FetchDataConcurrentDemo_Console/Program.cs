using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Async_FetchDataConcurrentDemo_Console
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Fetching data from APIs...\n");

            await Task.WhenAll(GetUsersAsync(), GetOrdersAsync(), GetProductsAsync());

            Console.WriteLine("\nAll data fetched successfully!");
        }

        static async Task GetUsersAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                string usersApi = "http://localhost:5297/api/Employees"; 
                Console.WriteLine("Fetching users...");
                string response = await client.GetStringAsync(usersApi);
                await Task.Delay(500); 

                Console.WriteLine("\n--- USERS DATA ---");
                Console.WriteLine(response);
            }
        }

        static async Task GetOrdersAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                string ordersApi = "http://localhost:5191/api/Ornaments\r\n"; 
                Console.WriteLine("Fetching orders...");
                string response = await client.GetStringAsync(ordersApi);
                await Task.Delay(500);

                Console.WriteLine("\n--- ORDERS DATA ---");
                Console.WriteLine(response);
            }
        }

        static async Task GetProductsAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                string productsApi = "http://localhost:5057/api/Products"; 
                Console.WriteLine("Fetching products...");
                string response = await client.GetStringAsync(productsApi);
                await Task.Delay(500);

                Console.WriteLine("\n--- PRODUCTS DATA ---");
                Console.WriteLine(response);
            }
        }
    }
    }

