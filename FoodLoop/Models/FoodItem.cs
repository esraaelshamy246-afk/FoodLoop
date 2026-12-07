using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace FoodLoop.Models
    {
        public class FoodItem
        {
            public string Name { get; set; }
            public string Location { get; set; }
            public int Id { get; set; }
            public int DonorId { get; set; }
            public string status { get; set; }
            public int Quantity { get; set; }
            public DateTime ExpiryDate { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public string Unit { get; set; }
            public string ImagePath { get; set; }
            public FoodItem()
            {
                Name = "";
                Category = "";
                Description = "";
                Unit = "";
                Location = "";
                status = "Available";
                ImagePath = "";
            }
        }
    }


