using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class ServerConnection
    {
        HttpClient client = new HttpClient();
        string baseUrl = "";

        public List<Brand> brands = new List<Brand>();
        public List<Car> cars = new List<Car>();
        public List<Owner> owners = new List<Owner>();

        public ServerConnection(string url)
        {
            if (!url.StartsWith("http://"))
            {
                throw new Exception("Hibás URL, http://-el kell kezdődnie!");
            }
            baseUrl = url;
        }

        public async Task<List<Brand>> GetBrands()
        {
            List<Brand> result = new List<Brand>();
            string url = baseUrl + "/manufacturer";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                result = JsonSerializer.Deserialize<List<Brand>>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return result;
        }

        public async Task<List<Car>> GetCars()
        {
            List<Car> result = new List<Car>();
            string url = baseUrl + "/cars";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                result = JsonSerializer.Deserialize<List<Car>>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return result;
        }

        public async Task<List<Owner>> GetOwners()
        {
            List<Owner> result = new List<Owner>();
            string url = baseUrl + "/owner";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                result = JsonSerializer.Deserialize<List<Owner>>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return result;
        }

        public async Task<Message> PostBrand(string name, int startyear, string country, int makeyear)
        {
            Message message = new Message();
            string url = baseUrl + "/manufacturer";
            try
            {
                var jsonData = new
                {
                    name = name,
                    startYear = startyear,
                    country = country,
                    makeYear = makeyear
                };
                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }

        public async Task<Message> PostCar(int brandid, string model, string performance, int makeyear, int wheelsize)
        {
            Message message = new Message();
            string url = baseUrl + "/cars";
            try
            {
                var jsonData = new
                {
                    brandID = brandid,
                    model = model,
                    performance = performance,
                    makeYear = makeyear,
                    wheelSize = wheelsize
                };
                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }

        public async Task<Message> PostOwner(int carid, string name, string address, int birthyear)
        {
            Message message = new Message();
            string url = baseUrl + "/owner";
            try
            {
                var jsonData = new
                {
                    carID = carid,
                    name = name,
                    address = address,
                    birthYear = birthyear
                };
                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }


        public async Task<Message> DeleteItem<T>(int id)
        {
            string url = "";
            Type type = typeof(T);
            Message message = new Message();

            if (type == typeof(Brand))
            {
                url = baseUrl + "/manufacturer/" + id;
            }
            else if (type == typeof(Car))
            {
                url = baseUrl + "/cars/" + id;
            }
            else if (type == typeof(Owner))
            {
                url = baseUrl + "/owner/" + id;
            }

            try
            {
                HttpResponseMessage response = await client.DeleteAsync(url);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }
    }

}
