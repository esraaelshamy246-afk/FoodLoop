using FoodLoop.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FoodLoop
{
    public partial class FoodCard : UserControl
    {
        private FoodItem currentFood;
        public FoodCard()
        {
            InitializeComponent();
        }

        public void SetData(string name, string category,
    string location, string qty, Image img, FoodItem foodItem)
        {
            currentFood = foodItem;

            lblName.Text = foodItem.Name;
            lblcategory.Text = foodItem.Category;
            lblLocation.Text = foodItem.Location;
            lblQty.Text = "Quantity: " + foodItem.Quantity;
            picFood.Image = img;
        }
        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDetails_Click(object sender, EventArgs e)
        {

            if (currentFood == null)
                return;

            var result = MessageBox.Show(
                "Food Name: " + currentFood.Name +
                "\nCategory: " + currentFood.Category +
                "\nLocation: " + currentFood.Location +
                "\nQuantity: " + currentFood.Quantity +
                "\n\nDo you want to request this food?",
                "Food Details",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                bool exists = RequestStore.Requests.Any(r =>
                    r.Food == currentFood && r.Status == "Pending");

                if (exists)
                {
                    MessageBox.Show("You already requested this food");
                    return;
                }

                RequestStore.Requests.Add(new FoodRequest
                {
                    Food = currentFood,
                    RequestDate = DateTime.Now,
                    Status = "Pending"
                });

                MessageBox.Show("Request sent!");
            }
        }
    }
    }

