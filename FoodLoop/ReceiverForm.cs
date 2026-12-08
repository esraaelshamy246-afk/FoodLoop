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
    public partial class ReceiverForm : Form
    {
        private FoodSearchManager searchManager = new FoodSearchManager();

        private List<FoodItem> allFoods = new List<FoodItem>();

        public ReceiverForm()
        {
            InitializeComponent();

            this.Load += ReceiverForm_Load;
        }

        private void ReceiverForm_Load(object sender, EventArgs e)
        {
            allFoods = new List<FoodItem>
            {
                new FoodItem
                {
                    Name = "Pizza",
                    Category = "Fast Food",
                    Location = "Cairo",
                    Quantity = 3
                },

                new FoodItem
                {
                    Name = "Salad",
                    Category = "Vegetables",
                    Location = "Giza",
                    Quantity = 5
                },

                new FoodItem
                {
                    Name = "Bread",
                    Category = "Bakery",
                    Location = "Cairo",
                    Quantity = 10
                }
            };

            searchManager.BuildSearchIndex(allFoods);

            foreach (FoodItem food in allFoods)
                AddCard(food);
        }

        private void AddCard(FoodItem food)
        {
            Image img = null;

            if (food.Name == "Pizza")
                img = Properties.Resources.pizza;
            else if (food.Name == "Salad")
                img = Properties.Resources.salad;
            else if (food.Name == "Bread")
                img = Properties.Resources.bread;

            var card = new FoodCard();
            card.SetData(food.Name, food.Category, food.Location,
                food.Quantity + " portions", img, food);
            flowFood.Controls.Add(card);
        }

        private void ShowCards(List<FoodItem> results)
        {
            flowFood.Controls.Clear();

            foreach (FoodItem food in results)
                AddCard(food);
        }

        private void ShowCategory(string category)
        {
            ShowCards(searchManager.SearchByCategory(category));
        }
        private void ShowRequests(string title, List<FoodRequest> list)
        {
            var form = new Form
            {
                Text = title,
                Size = new Size(450, 350),
                StartPosition = FormStartPosition.CenterParent
            };

            var box = new ListBox { Dock = DockStyle.Fill };

            foreach (var r in list)
                box.Items.Add(r.Food.Name + " | " + r.Food.Location +
                    " | " + r.Status + " | " + r.RequestDate.ToString("g"));

            if (list.Count == 0)
                box.Items.Add("No requests yet");

            form.Controls.Add(box);
            form.ShowDialog();
        }

        private void btnMyRequests_Click(object sender, EventArgs e)
        {
            ShowRequests("My Requests",
                RequestStore.Requests.Where(r => r.Status == "Pending").ToList());
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowRequests("Request History", RequestStore.Requests.ToList());
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblAvail_Click(object sender, EventArgs e)
        {
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Please enter search text");
                return;
            }

            List<FoodItem> results = new List<FoodItem>();

            string searchType = cboSearchBy.Text;

            if (searchType == "Name")
            {
                results = searchManager.SearchByName(searchText);
            }
            else if (searchType == "Category")
            {
                results = searchManager.SearchByCategory(searchText);
            }
            else if (searchType == "Location")
            {
                results = searchManager.SearchByLocation(searchText);
            }
            else
            {
                MessageBox.Show("Please select search type");
                return;
            }

            ShowCards(results);

            if (results.Count == 0)
                MessageBox.Show("No food found");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            ShowCards(allFoods);
            txtSearch.Clear();
        }
        private void btnFastFood_Click(object sender, EventArgs e)
        {
            ShowCategory("Fast Food");
        }

        private void guna2Buton1_Click(object sender, EventArgs e)
        {
            ShowCategory("Meals");
        }

        private void btnFruits_Click(object sender, EventArgs e)
        {
            ShowCategory("Fruits");
        }

        private void btnVegetables_Click(object sender, EventArgs e)
        {
            ShowCategory("Vegetables");
        }

        private void btnBakery_Click(object sender, EventArgs e)
        {
            ShowCategory("Bakery");
        }

        private void btnDrinks_Click(object sender, EventArgs e)
        {
            ShowCategory("Drinks");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
    "Are you sure you want to logout?",
    "Logout",
    MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }
    }
}