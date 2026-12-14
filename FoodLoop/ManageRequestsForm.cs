
using FoodLoop.Managers;
using FoodLoop.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FoodLoop
{
    public partial class ManageRequestsForm : Form
    {
        private FoodManager foodManager;
        private MyDonationsFormcs donationsForm;

        public ManageRequestsForm(FoodManager foodManager)
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;

            this.foodManager = foodManager;

            SetupGridColumns();
            SetupSearchBox();

            btnApprrove.Click += btnApprove_Click;
            btnReject.Click += btnReject_Click;
            btnRefresh.Click += btnRefresh_Click;

            btnDashboard.Click += btnDashboard_Click;
            btnRequests.Click += btnRequests_Click;
            btnFood.Click += btnFood_Click;
            btnHistory.Click += btnHistory_Click;
            btnLogout.Click += btnLogout_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.Leave += txtSearch_Leave;

            LoadRequests();
            UpdateStatistics();
        }

        public ManageRequestsForm()
            : this(new FoodManager())
        {
        }

        private void SetupGridColumns()
        {
            dgvRequests.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRequests.AllowUserToResizeColumns = false;
            dgvRequests.AllowUserToResizeRows = false;
            dgvRequests.RowHeadersVisible = false;

            dgvRequests.Columns["colFood"].FillWeight = 25;
            dgvRequests.Columns["colLocation"].FillWeight = 25;
            dgvRequests.Columns["colDate"].FillWeight = 25;
            dgvRequests.Columns["colStatus"].FillWeight = 25;

            dgvRequests.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvRequests.ScrollBars = ScrollBars.Both;
        }

        private void SetupSearchBox()
        {
            txtSearch.Text = "🔍 Search Requests";
            txtSearch.ForeColor = Color.Gray;
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "🔍 Search Requests")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "🔍 Search Requests";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void LoadRequests()
        {
            dgvRequests.Rows.Clear();

            foreach (FoodRequest request in RequestStore.Requests)
            {
                string foodName = request.Food != null
                    ? request.Food.Name
                    : "Unknown";

                string location = request.Food != null
                    ? request.Food.Location
                    : "Unknown";

                int rowIndex = dgvRequests.Rows.Add(
                    foodName,
                    location,
                    request.RequestDate.ToShortDateString(),
                    request.Status
                );

                dgvRequests.Rows[rowIndex].Tag = request;
            }

            ApplySearch();
        }

        private void UpdateStatistics()
        {
            lblTotal.Text =
                RequestStore.Requests.Count.ToString();

            lblPending.Text =
                RequestStore.Requests.Count(
                    r => r.Status == "Pending"
                ).ToString();

            lblApproved.Text =
                RequestStore.Requests.Count(
                    r => r.Status == "Approved"
                ).ToString();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request.");
                return;
            }

            FoodRequest request =
                dgvRequests.SelectedRows[0].Tag as FoodRequest;

            if (request != null && request.Status == "Pending")
            {
                request.Status = "Approved";

                MessageBox.Show("Request approved successfully!");

                LoadRequests();
                UpdateStatistics();
            }
            else
            {
                MessageBox.Show("This request is not pending.");
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request.");
                return;
            }

            FoodRequest request =
                dgvRequests.SelectedRows[0].Tag as FoodRequest;

            if (request != null && request.Status == "Pending")
            {
                request.Status = "Rejected";

                MessageBox.Show("Request rejected successfully!");

                LoadRequests();
                UpdateStatistics();
            }
            else
            {
                MessageBox.Show("This request is not pending.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRequests();
            UpdateStatistics();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim().ToLower();

            if (search == "🔍 search requests" ||
                search == "search requests")
            {
                search = "";
            }

            foreach (DataGridViewRow row in dgvRequests.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string foodName =
                    row.Cells[0].Value?.ToString().ToLower() ?? "";

                string location =
                    row.Cells[1].Value?.ToString().ToLower() ?? "";

                row.Visible =
                    foodName.Contains(search) ||
                    location.Contains(search);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            DonorForm form = new DonorForm();
            form.Show();
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            LoadRequests();
            UpdateStatistics();
        }

        private void btnFood_Click(object sender, EventArgs e)
        {
            if (donationsForm == null || donationsForm.IsDisposed)
            {
                donationsForm = new MyDonationsFormcs();

                donationsForm.FormClosed += (s, args) =>
                {
                    donationsForm = null;
                };

                donationsForm.Show();
            }
            else
            {
                donationsForm.Activate();
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm1 form = new LoginForm1();
            form.Show();
            this.Close();
        }

        private void pnl1Sidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void dgvRequests_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnAprrove_Click(object sender, EventArgs e)
        {
        }

        private void lblRecentRequests_Click(object sender, EventArgs e)
        {
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
        }

        private void ManageRequestsForm_Load(object sender, EventArgs e)
        {
        }
    }
}
