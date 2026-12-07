using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FoodLoop.Models;
using FoodLoop.Managers;
using System.IO;

namespace FoodLoop
{
    public partial class DonorForm : Form
    {
        private FoodManager foodManager = new FoodManager();
        public DonorForm()
        {
           
            InitializeComponent();
            picFood.Image = CropToFill(picFood.Image, picFood.Width, picFood.Height);

        }
        private Image CropToFill(Image image, int width, int height)
        {
            float ratio = Math.Max(
                (float)width / image.Width,
                (float)height / image.Height
            );

            int newWidth = (int)(image.Width * ratio);
            int newHeight = (int)(image.Height * ratio);

            Bitmap result = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(result))
            {
                g.DrawImage(image,
                    new Rectangle(
                        (width - newWidth) / 2,
                        (height - newHeight) / 2,
                        newWidth,
                        newHeight
                    ));
            }

            return result;
        }
        private void LoadDonationCards()
        {
            flpMyDonations.Controls.Clear();

            List<FoodItem> foods = foodManager.GetAllFoodItems();

            foreach (FoodItem food in foods)
            {
                // هننشئ كارت لكل تبرع هنا
                Guna.UI2.WinForms.Guna2ShadowPanel card =
                new Guna.UI2.WinForms.Guna2ShadowPanel();

                card.Size = new Size(195, 145);
                card.FillColor = Color.White;
               
                card.Margin = new Padding(8);

                Label foodName = new Label();
                foodName.Text = food.Name;
                foodName.Location = new Point(10, 90);
                foodName.AutoSize = true;
                foodName.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                foodName.ForeColor = Color.FromArgb(38, 59, 50);
                foodName.BackColor = Color.Transparent;

                Label quantity = new Label();
                quantity.Text = food.Quantity + " " + food.Unit;
                quantity.Location = new Point(10, 115);
                quantity.AutoSize = true;
                quantity.Font = new Font("Segoe UI", 9);
                quantity.ForeColor = Color.FromArgb(113, 128, 120);
                Guna.UI2.WinForms.Guna2PictureBox foodPicture =
                    new Guna.UI2.WinForms.Guna2PictureBox();

                foodPicture.Size = new Size(175, 75);
                foodPicture.Location = new Point(10, 8);
                foodPicture.SizeMode = PictureBoxSizeMode.Zoom;
                foodPicture.BorderRadius = 10;

                if (!string.IsNullOrEmpty(food.ImagePath) && File.Exists(food.ImagePath))
                {
                    using (Image original = Image.FromFile(food.ImagePath))
                    {
                        foodPicture.Image = CropToFill(
                            original, foodPicture.Width, foodPicture.Height);
                    }
                }

                card.Controls.Add(foodPicture);
                card.Controls.Add(foodName);
                card.Controls.Add(quantity);

                flpMyDonations.Controls.Add(card);
            }
        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void pnlTopNav_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void picFood_Paint(object sender, PaintEventArgs e)
        {
         
            if (picFood.Image == null) return;

            Image img = picFood.Image;

            float targetRatio = (float)picFood.Width / picFood.Height;
            float imageRatio = (float)img.Width / img.Height;

            Rectangle src;

            if (imageRatio > targetRatio)
            {
                int newWidth = (int)(img.Height * targetRatio);
                int x = (img.Width - newWidth) / 2;
                src = new Rectangle(x, 0, newWidth, img.Height);
            }
            else
            {
                int newHeight = (int)(img.Width / targetRatio);
                int y = (img.Height - newHeight) / 2;
                src = new Rectangle(0, y, img.Width, newHeight);
            }

            e.Graphics.DrawImage(img,
                new Rectangle(0, 0, picFood.Width, picFood.Height),
                src,
                GraphicsUnit.Pixel);
        }

        private void guna2PictureBox2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            MyDonationsFormcs myDonationsForm = new MyDonationsFormcs();
            myDonationsForm.Show();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            MyDonationsFormcs myDonationsForm = new MyDonationsFormcs();
            myDonationsForm.Show();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }
    }
    }

