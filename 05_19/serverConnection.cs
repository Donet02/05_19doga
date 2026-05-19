using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _05_19
{
    public class serverConnection
    {
        HttpClient client = new();
        public serverConnection(string url) 
        {
            client.BaseAddress = new Uri(url);

        }
        public async Task<List<fish>> GetFish()
        {
            try
            {
                HttpResponseMessage res = await client.GetAsync("/fish");
                res.EnsureSuccessStatusCode();
                List<fish> result = JsonSerializer.Deserialize<List<fish>>(await res.Content.ReadAsStringAsync());
                return result;
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
                return null;
            }
        }
        public async Task<bool> PostFish(string type, double weight)
        {
            try
            {
                var igen = new { type, weight };
                string json = JsonSerializer.Serialize(igen);
                StringContent sendThis = new StringContent(json, Encoding.UTF8, "Application/Json");
                HttpResponseMessage response = await client.PostAsync("/fish", sendThis);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
                return false;
            }


        }
    }
}
