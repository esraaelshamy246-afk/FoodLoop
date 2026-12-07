using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FoodLoop.Managers;

namespace FoodLoop
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            cmbRole.Items.Clear();
            cmbRole.Items.Add("Donor");
            cmbRole.Items.Add("Receiver");
            cmbRole.SelectedIndex = -1;

            // Full Name Icon
            txtFullName.IconLeft = CreateIcon(IconChar.User);
            txtFullName.IconLeftSize = new Size(24, 24);
            txtFullName.IconLeftOffset = new Point(10, 0);

            // Email Icon
            txtEmail.IconLeft = CreateIcon(IconChar.Envelope);
            txtEmail.IconLeftSize = new Size(24, 24);
            txtEmail.IconLeftOffset = new Point(10, 0);

            // Password Icon
            txtPassword.IconLeft = CreateIcon(IconChar.Lock);
            txtPassword.IconLeftSize = new Size(24, 24);
            txtPassword.IconLeftOffset = new Point(10, 0);


            IconPictureBox registerIcon = new IconPictureBox();
            registerIcon.IconChar = IconChar.UserPlus;
            registerIcon.IconColor = Color.White;
            registerIcon.IconSize = 24;
            registerIcon.Size = new Size(24, 24);
            registerIcon.BackColor = Color.Transparent;
            registerIcon.Location = new Point(
                btnRegister.Left + 20,
                btnRegister.Top + (btnRegister.Height - 24) / 2
            );
            this.Controls.Add(registerIcon);
            registerIcon.BringToFront();


            IconPictureBox backIcon = new IconPictureBox();
            backIcon.IconChar = IconChar.ArrowLeft;
            backIcon.IconColor = Color.FromArgb(11, 51, 35);
            backIcon.IconSize = 24;
            backIcon.Size = new Size(24, 24);
            backIcon.BackColor = Color.Transparent;
            backIcon.Location = new Point(
                btnBackToLogin.Left + 20,
                btnBackToLogin.Top + (btnBackToLogin.Height - 24) / 2
            );
            this.Controls.Add(backIcon);
            backIcon.BringToFront();

        }


        private Image CreateIcon(IconChar iconChar)
        {
            IconPictureBox icon = new IconPictureBox();

            icon.IconChar = iconChar;
            icon.IconColor = Color.FromArgb(11, 51, 35);
            icon.IconSize = 24;

            Bitmap image = new Bitmap(24, 24);

            icon.DrawToBitmap(
                image,
                new Rectangle(0, 0, 24, 24)
            );

            icon.Dispose();

            return image;
        }


        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            User newUser = new User();

            newUser.FullName = txtFullName.Text.Trim();
            newUser.Email = txtEmail.Text.Trim();
            newUser.Password = txtPassword.Text;
            newUser.Role = cmbRole.SelectedItem.ToString();

            UserManager manager = new UserManager();

            bool isRegistered = manager.RegisterUser(newUser);

            if (!isRegistered)
            {
                MessageBox.Show("This email is already registered.");
                return;
            }

            MessageBox.Show("Registered successfully!");
            ActionHistory history = new ActionHistory();
            history.PushAction("User Registered: " + newUser.FullName);

            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            LoginForm1 login = new LoginForm1();

            login.Show();

            this.Hide();
        }

    }
}
