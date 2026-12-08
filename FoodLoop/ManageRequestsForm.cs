using FoodLoop.Managers;
using FoodLoop.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FoodLoop
{
    public partial class ManageRequestsForm : Form
    {
        private RequestManager requestManager;
        private FoodManager foodManager;

        public ManageRequestsForm(
            RequestManager requestManager,
            FoodManager foodManager)
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;

            this.requestManager = requestManager;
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
            : this(new RequestManager(), new FoodManager())
        {
        }

        private void SetupGridColumns()
        {
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.AllowUserToResizeColumns = false;
            dgvRequests.AllowUserToResizeRows = false;
            dgvRequests.RowHeadersVisible = false;

            foreach (DataGridViewColumn col in dgvRequests.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.MinimumWidth = 80;
            }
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

            foreach (DonationRequest request in requestManager.GetAllRequests())
            {
                FoodItem food =
                    foodManager.FindFoodById(request.FoodId);

                string foodName = food != null
                    ? food.Name
                    : "Unknown";

                string location = food != null
                    ? food.Location
                    : "Unknown";

                int rowIndex = dgvRequests.Rows.Add(
                    foodName,
                    location,
                    request.RequestDate.ToShortDateString(),
                    request.Status
                );

                dgvRequests.Rows[rowIndex].Tag = request.RequestId;
            }

            ApplySearch();
        }

        private void UpdateStatistics()
        {
            lblTotal.Text =
                requestManager.GetTotalRequests().ToString();

            lblPending.Text =
                requestManager.GetPendingCount().ToString();

            lblApproved.Text =
                requestManager.GetApprovedCount().ToString();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request.");
                return;
            }

            int requestId = Convert.ToInt32(
                dgvRequests.SelectedRows[0].Tag
            );

            if (requestManager.ApproveRequest(requestId))
            {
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

            int requestId = Convert.ToInt32(
                dgvRequests.SelectedRows[0].Tag
            );

            if (requestManager.RejectRequest(requestId))
            {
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

            if (search == "🔍 search requests" || search == "search requests")
                search = "";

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
            this.Hide();
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            LoadRequests();
            UpdateStatistics();
        }

        private void btnFood_Click(object sender, EventArgs e)
        {
            MyDonationsFormcs form = new MyDonationsFormcs();
            form.Show();
            this.Hide();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            MessageBox.Show("History page is coming soon.");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
           LoginForm1 form = new LoginForm1();
            form.Show();
            this.Hide();
        }

        private void pnl1Sidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void dgvRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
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