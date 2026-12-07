
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace FoodLoop
{
    public static class UserStore
    {
        private static string filePath =
            Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "users.json");

        public static List<User> Users = LoadUsers();

        private static List<User> LoadUsers()
        {
            if (!File.Exists(filePath))
            {
                return new List<User>();
            }

            string json = File.ReadAllText(filePath);

            return JsonConvert.DeserializeObject<List<User>>(json)
                   ?? new List<User>();
        }

        public static void SaveUsers()
        {
            string json = JsonConvert.SerializeObject(Users, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}
