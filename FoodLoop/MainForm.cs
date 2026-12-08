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
    public partial class MainForm : Form
    {
        private User currentUser;


        public MainForm(User user)
        {
            InitializeComponent();

            currentUser = user;
        }
        private void btnDonateFood_Click(object sender, EventArgs e)
        {
            DonorForm donorForm = new DonorForm();
            donorForm.Show();
        }
        private void lblLogo_Click(object sender, EventArgs e)
        {

        }

        private void lblTagLine_Click(object sender, EventArgs e)
        {

        }

        private void btnAbout_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {

        }

        private void lblHeroDescription_Click(object sender, EventArgs e)
        {

        }

        private void lblHeroNote_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void lblAboutTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblWasteCardTitle_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblFoodOptionsDescription_Click(object sender, EventArgs e)
        {

        }

        private void lblStep1Description_Click(object sender, EventArgs e)
        {

        }

        private void lblStep1Title_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel11_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void lblMissionTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnGetStarted_Click(object sender, EventArgs e)
        {

        }

        private void btnReceiveFood_Click(object sender, EventArgs e)
        {
            ReceiverForm receiverForm = new ReceiverForm();
            receiverForm.Show();
        }

        private void guna2HtmlLabel12_Click(object sender, EventArgs e)
        {

        }

        private void lblWasteCardDescription_Click(object sender, EventArgs e)
        {

        }
    }
}
