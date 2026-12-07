using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Newtonsoft.Json;


namespace FoodLoop.Managers
{
    public class UserManager
    {
        private string filePath = Path.Combine( Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "foodloop",
            "users.json");

        public List<User> Users { get; set; }

        public UserManager()
        {
            LoadUsers();
        }

        public void LoadUsers()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);

                Users = JsonConvert.DeserializeObject<List<User>>(json)
                        ?? new List<User>();
            }
            else
            {
                Users = new List<User>();
            }
        }

        public void SaveUsers()
        {
           MessageBox.Show(
               "saved: " + File.Exists(filePath)+
               "\nPath: " + filePath+
               "\nUsers: " + Users.Count);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            try
            {
                string json = JsonConvert.SerializeObject(
                    Users, Formatting.Indented);

                File.WriteAllText(filePath, json);

                MessageBox.Show("Saved successfully at:\n" + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save Error:\n" + ex.Message);
            }
        }
        public bool RegisterForm(User user)
        {
            foreach (User existingUser in Users)
            {
                if (existingUser.Email.Equals(
                    user.Email, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            Users.Add(user);
            SaveUsers();

            return true;
        }
    }
}