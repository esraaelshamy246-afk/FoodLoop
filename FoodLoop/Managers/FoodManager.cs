using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using FoodLoop.Models;
using System.Security.Cryptography.X509Certificates;

namespace FoodLoop.Managers
{
    
        public class FoodNode
        {
            public FoodItem Data { get; set; }
            public FoodNode Next { get; set; }
            public FoodNode(FoodItem food)
            { 
                Data = food;
                Next = null;
            }
        }
        public class FoodManager
        {
            private FoodNode head;
        private string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fooditems.json");
        public FoodManager()
        {
            head = null;
            LoadFromFile();
        }
        public void AddFood(FoodItem food)
        {
            FoodNode newNode = new FoodNode(food);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                FoodNode current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            SaveToFile();
        }
        private void SaveToFile()
        {
            List<FoodItem> foods = new List<FoodItem>();
            FoodNode current = head;
            while (current != null)
            {
                foods.Add(current.Data);
                current = current.Next;
            }
            string json = JsonConvert.SerializeObject(foods, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
        private void LoadFromFile()
        {
            if (!File.Exists(filePath))
                return;

            string json = File.ReadAllText(filePath);
            List<FoodItem> foods = JsonConvert.DeserializeObject<List<FoodItem>>(json);
            if (foods == null)
                return;
            foreach (FoodItem food in foods)
            {
                FoodNode newNode = new FoodNode(food);
                if (head == null)
                {
                    head = newNode;
                }
                else
                {
                    FoodNode current = head;
                    while (current.Next != null)
                    {
                        current = current.Next;
                    }
                    current.Next = newNode;
                }
            }
        }
            public bool UpdateFood(int id, FoodItem updatedFood)
        {
            FoodNode current = head;
            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    updatedFood.Id = id;

                    current.Data= updatedFood;
                    
                    SaveToFile();
                    return true; // Update successful
                }
                current = current.Next;
            }
            return false; // Food item with the given ID not found
        }
        public bool DeleteFood(int id)
        {
            if (head == null)
                return false;
            if (head.Data.Id == id)
            {
                head = head.Next;
                SaveToFile();
                return true; // Deletion successful
            }
            FoodNode current = head;
            while (current.Next != null)
            {
                if (current.Next.Data.Id == id)
                {
                    current.Next = current.Next.Next;
                    SaveToFile();
                    return true; // Deletion successful
                }
                current = current.Next;
            }
            return false; // Food item with the given ID not found
        }
        public FoodItem FindFoodById(int id)
        {
            FoodNode current = head;
            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    return current.Data;
                }
                current = current.Next;
            }
            return null; // Food item with the given ID not found
        }
        public List<FoodItem> GetAllFoodItems()
        {
            List<FoodItem> foods = new List<FoodItem>();
            FoodNode current = head;
            while (current != null)
            {
                foods.Add(current.Data);
                current = current.Next;
            }
            return foods;
        }

    }
    }
    

