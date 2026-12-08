using FoodLoop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodLoop
{

        public class FoodRequest
        {
            public FoodItem Food { get; set; }
            public DateTime RequestDate { get; set; }
            public string Status { get; set; } = "Pending";
        }

        public static class RequestStore
        {
            public static List<FoodRequest> Requests = new List<FoodRequest>();
        }
    }


