using System;
using System.Drawing;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class BookingHistory : Form
    {
        private readonly bool customerView;

        public BookingHistory() : this(false)
        {
        }

        public BookingHistory(bool customerView)
        {
            InitializeComponent();
            this.customerView = customerView;
        }

        private void BookingHistory_Load(object sender, EventArgs e)
        {
            SetupGridStyle();
            LoadHistory();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterHistory();
        }

        private void picSearch_Click(object sender, EventArgs e)
        {
            FilterHistory();
        }

        private void picBack_Click(object sender, EventArgs e)
        {
            Form nextForm = customerView ? (Form)new Home() : new AdminDashboard();
            nextForm.Show();
            Close();
        }

        private void SetupGridStyle()
        {
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.MultiSelect = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.RowTemplate.Height = 40;

            dgvHistory.BackgroundColor = Color.FromArgb(40, 30, 38);
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(108, 64, 70);
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistory.DefaultCellStyle.BackColor = Color.FromArgb(40, 30, 38);
            dgvHistory.DefaultCellStyle.ForeColor = Color.White;
            dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(108, 64, 70);
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvHistory.Columns.Clear();
            dgvHistory.Columns.Add("BookingID", "Booking ID");
            dgvHistory.Columns.Add("Customer", "Customer");
            dgvHistory.Columns.Add("Movie", "Movie");
            dgvHistory.Columns.Add("Seats", "Seats");
            dgvHistory.Columns.Add("ShowTime", "ShowTime");
            dgvHistory.Columns.Add("Total", "Total");

            foreach (DataGridViewColumn column in dgvHistory.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void LoadHistory()
        {
            dgvHistory.Rows.Clear();

            string currentCustomerName = AuthenticationService.CurrentCustomer != null
                ? AuthenticationService.CurrentCustomer.FullName
                : null;

            string query = txtSearch.Text != null ? txtSearch.Text.Trim() : string.Empty;

            foreach (Booking booking in BookingService.GetHistory())
            {
                if (customerView)
                {
                    if (string.IsNullOrWhiteSpace(currentCustomerName) ||
                        !string.Equals(booking.Customer, currentCustomerName, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                string movieTitle = booking.Movie != null ? booking.Movie.Title : string.Empty;
                string showTime = booking.Movie != null ? booking.Movie.Showtimes : string.Empty;

                if (!string.IsNullOrEmpty(query))
                {
                    bool matchesMovie = ContainsIgnoreCase(movieTitle, query);
                    bool matchesCustomer = ContainsIgnoreCase(booking.Customer, query);
                    bool matchesId = ContainsIgnoreCase(booking.Id, query);

                    if (!matchesMovie && !matchesCustomer && !matchesId)
                        continue;
                }

                int rowIndex = dgvHistory.Rows.Add(
                    booking.Id,
                    booking.Customer,
                    movieTitle,
                    booking.Seats,
                    showTime,
                    booking.TotalPrice.ToString("C2"));
                dgvHistory.Rows[rowIndex].Tag = booking;
            }
        }

        private void FilterHistory()
        {
            LoadHistory();
        }

        private static bool ContainsIgnoreCase(string source, string value)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
