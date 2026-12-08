using FoodLoop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodLoop
{
    public class FoodSearchManager
    {
        private Dictionary<string, List<FoodItem>> foodIndex
            = new Dictionary<string, List<FoodItem>>();


        public void BuildSearchIndex(List<FoodItem> foods)
        {
            foodIndex.Clear();

            foreach (FoodItem food in foods)
            {
                AddToIndex(food);
            }
        }
        public void AddToIndex(FoodItem food)
        {
            string key = food.Name.ToLower().Trim();

            if (!foodIndex.ContainsKey(key))
                foodIndex[key] = new List<FoodItem>();

            foodIndex[key].Add(food);
        }
        public void RemoveFromIndex(FoodItem food)
        {
            string key = food.Name.ToLower().Trim();

            if (foodIndex.ContainsKey(key))
            {
                foodIndex[key].Remove(food);

                if (foodIndex[key].Count == 0)
                    foodIndex.Remove(key);
            }
        }
    
    public List<FoodItem> SearchByName(string name)
        {
            return foodIndex
                .Where(x => x.Key.Contains(name.ToLower().Trim()))
                .SelectMany(x => x.Value)
                .ToList();
        }

        public List<FoodItem> SearchByCategory(string category)
        {
            return foodIndex.Values
                .SelectMany(x => x)
                .Where(f => f.Category.Equals(
                    category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<FoodItem> SearchByLocation(string location)
        {
            return foodIndex.Values
                .SelectMany(x => x)
                .Where(f => f.Location.IndexOf(
                    location, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }
    } 
}
