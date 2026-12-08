using System;

namespace FoodLoop.Models
{
    public class DonationRequest
    {
        public int RequestId { get; set; }
        public int FoodId { get; set; }
        public int ReceiverId { get; set; }
        public int RequestedQuantity { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = "Pending";
        public FoodItem Food { get; set; }
    }
}