using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;
using FoodLoop.Managers;


namespace FoodLoop
{
    public partial class LoginForm1 : Form
    {


        public LoginForm1()
        {
            InitializeComponent();

            txtEmail.IconLeft = CreateIcon(IconChar.Envelope);
            txtEmail.IconLeftSize = new Size(24, 24);
            txtEmail.IconLeftOffset = new Point(10, 0);

            txtPassword.IconLeft = CreateIcon(IconChar.Lock);
            txtPassword.IconLeftSize = new Size(24, 24);
            txtPassword.IconLeftOffset = new Point(10, 0);

            IconPictureBox loginIcon = new IconPictureBox();
            loginIcon.IconChar = IconChar.RightToBracket;
            loginIcon.IconColor = Color.White;
            loginIcon.IconSize = 24;
            loginIcon.Size = new Size(24, 24);
            loginIcon.BackColor = Color.Transparent;
            loginIcon.Location = new Point(btnLogin.Left + 20, btnLogin.Top + (btnLogin.Height - 24) / 2);
            this.Controls.Add(loginIcon);

            IconPictureBox registerIcon = new IconPictureBox();
            registerIcon.IconChar = IconChar.UserPlus;
            registerIcon.IconColor = Color.FromArgb(11, 51, 35);
            registerIcon.IconSize = 26;
            registerIcon.Size = new Size(26, 26);
            registerIcon.BackColor = Color.Transparent;
            registerIcon.Location = new Point(btnCreateAccount.Left+20 , btnCreateAccount.Top + (btnCreateAccount.Height - 24)/2 );
            this.Controls.Add(registerIcon);
            registerIcon.BringToFront();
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm1_Load(object sender, EventArgs e)
        {

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            RegisterForm register = new RegisterForm();

            register.Show();

            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            UserManager manager = new UserManager();

            User loggedInUser = manager.LoginUser(
                txtEmail.Text.Trim(),
                txtPassword.Text
            );

            if (loggedInUser == null)
            {
                MessageBox.Show("Invalid email or password.");
                return;
            }

            MessageBox.Show("Welcome " + loggedInUser.FullName);
            ActionHistory history = new ActionHistory();
            history.PushAction("User Login: " + loggedInUser.FullName);

            MainForm mainForm = new MainForm(loggedInUser);
            mainForm.Show();
            this.Hide();

        }
    }
}
