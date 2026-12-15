using FoodLoop.Models;
using System;
using System.Collections.Generic;

namespace FoodLoop
{
    public class FoodSearchManager
    {
        private List<FoodItem> foods = new List<FoodItem>();

        public void BuildSearchIndex(List<FoodItem> items)
        {
            foods.Clear();
            if (items != null) foods.AddRange(items);
        }

        public void AddToIndex(FoodItem food)
        {
            if (food != null) foods.Add(food);
        }

        public void RemoveFromIndex(FoodItem food)
        {
            foods.Remove(food);
        }

        // Time: O(n)
        public List<FoodItem> SearchByName(string name)
        {
            List<FoodItem> result = new List<FoodItem>();
            if (string.IsNullOrWhiteSpace(name)) return result;
            string target = name.Trim().ToLower();

            for (int i = 0; i < foods.Count; i++)
                if (foods[i].Name.ToLower().Contains(target))
                    result.Add(foods[i]);
            return result;
        }

        // Time: O(n)
        public List<FoodItem> SearchByCategory(string category)
        {
            List<FoodItem> result = new List<FoodItem>();
            if (string.IsNullOrWhiteSpace(category)) return result;
            string target = category.Trim().ToLower();

            for (int i = 0; i < foods.Count; i++)
                if (foods[i].Category.ToLower() == target)
                    result.Add(foods[i]);
            return result;
        }

        // Time: O(n)
        public List<FoodItem> SearchByLocation(string location)
        {
            List<FoodItem> result = new List<FoodItem>();
            if (string.IsNullOrWhiteSpace(location)) return result;
            string target = location.Trim().ToLower();

            for (int i = 0; i < foods.Count; i++)
                if (foods[i].Location.ToLower().Contains(target))
                    result.Add(foods[i]);
            return result;
        }
    }
}