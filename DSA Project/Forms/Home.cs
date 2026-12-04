using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            panel1.Cursor = Cursors.Hand;
            panel2.Cursor = Cursors.Hand;
            panel3.Cursor = Cursors.Hand;

            panel1.Click += MoviePanel_Click;
            panel2.Click += MoviePanel_Click;
            panel3.Click += MoviePanel_Click;
            foreach (Control control in panel1.Controls) control.Click += MoviePanel_Click;
            foreach (Control control in panel2.Controls) control.Click += MoviePanel_Click;
            foreach (Control control in panel3.Controls) control.Click += MoviePanel_Click;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            SetupRecentBookingsTable();
            LoadRecentBookings();
        }

        private void MoviePanel_Click(object sender, EventArgs e)
        {
            Control clicked = sender as Control;
            Control panel = clicked;
            while (panel != null && panel.Parent != this && panel != panel1 && panel != panel2 && panel != panel3)
                panel = panel.Parent;

            if (panel == panel1) OpenMovieDetails("Tatta7");
            else if (panel == panel3) OpenMovieDetails("Titanic");
            else if (panel == panel2) OpenMovieDetails("Interstellar");
        }

        public void OpenMovieDetails(string title)
        {
            Movie movie = MovieService.FindByTitle(title);
            if (movie == null)
            {
                MessageBox.Show(this, "This movie is not available right now.", "Movie not found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MovieService.SelectedMovie = movie;
            using (MovieDetailsForm details = new MovieDetailsForm())
                details.ShowDialog(this);
            LoadRecentBookings();
        }

        private void picDiscover_Click(object sender, EventArgs e)
        {
            LoadRecentBookings();
        }

        private void picSearchMovies_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SearchMovieForm());
        }

        private void picMyBookings_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BookingHistory());
        }

        private void picLogout_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Login());
        }

        private void OpenChildForm(Form child)
        {
            if (child == null) return;
            Hide();
            child.StartPosition = FormStartPosition.CenterScreen;
            child.FormClosed += delegate { if (!IsDisposed) Show(); };
            child.Show();
        }

        public void SetupRecentBookingsTable()
        {
            dgvRecentBookings.Columns.Clear();
            dgvRecentBookings.AutoGenerateColumns = false;
            dgvRecentBookings.AllowUserToAddRows = false;
            dgvRecentBookings.AllowUserToDeleteRows = false;
            dgvRecentBookings.ReadOnly = true;
            dgvRecentBookings.MultiSelect = false;
            dgvRecentBookings.RowHeadersVisible = false;
            dgvRecentBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentBookings.BackgroundColor = Color.White;
            dgvRecentBookings.Columns.Add("BookingID", "BookingID");
            dgvRecentBookings.Columns.Add("Movie", "Movie");
            dgvRecentBookings.Columns.Add("ShowTime", "ShowTime");
            dgvRecentBookings.Columns.Add("Seats", "Seats");
            dgvRecentBookings.Columns.Add("Total", "Total");
            dgvRecentBookings.Columns.Add("Status", "Status");
        }

        public void LoadRecentBookings()
        {
            if (dgvRecentBookings.Columns.Count == 0)
                SetupRecentBookingsTable();

            dgvRecentBookings.Rows.Clear();
            object currentCustomer = GetStaticProperty("AuthenticationService", "CurrentCustomer");
            List<object> bookings = GetBookingRecords(currentCustomer);

            foreach (object booking in bookings.Take(5))
            {
                dgvRecentBookings.Rows.Add(
                    ReadValue(booking, "Id", "BookingId", "BookingID"),
                    ReadMovieTitle(booking),
                    ReadValue(booking, "ShowTime", "Showtime", "Time"),
                    ReadValue(booking, "Seats", "SeatNames", "SelectedSeats"),
                    ReadValue(booking, "Total", "TotalPrice", "Amount"),
                    "Confirmed");
            }
        }

        private static List<object> GetBookingRecords(object customer)
        {
            Type service = typeof(BookingService);
            string[] methodNames = {
                "GetRecentBookingsForCustomer", "GetCustomerBookings",
                "GetBookingsForCustomer", "GetRecentBookings", "GetAllBookings", "GetBookings"
            };

            foreach (string name in methodNames)
            {
                MethodInfo method = service.GetMethod(name, BindingFlags.Public | BindingFlags.Static);
                if (method == null) continue;

                ParameterInfo[] parameters = method.GetParameters();
                object result = null;
                try
                {
                    if (parameters.Length == 0) result = method.Invoke(null, null);
                    else if (parameters.Length == 1) result = method.Invoke(null, new object[] { customer });
                    else continue;
                }
                catch { continue; }

                IEnumerable items = result as IEnumerable;
                if (items == null || result is string) continue;

                List<object> records = new List<object>();
                foreach (object item in items)
                {
                    if (item == null) continue;
                    if (customer != null && name.IndexOf("Customer", StringComparison.OrdinalIgnoreCase) < 0 &&
                        !BelongsToCustomer(item, customer))
                        continue;
                    records.Add(item);
                }
                return records;
            }
            return new List<object>();
        }

        private static bool BelongsToCustomer(object booking, object customer)
        {
            object bookingCustomer = ReadObject(booking, "Customer", "BookedBy", "Owner");
            if (bookingCustomer == null) return true;
            string bookingId = Convert.ToString(ReadValue(bookingCustomer, "Id", "CustomerId", "Username"));
            string customerId = Convert.ToString(ReadValue(customer, "Id", "CustomerId", "Username"));
            return String.IsNullOrEmpty(bookingId) || String.IsNullOrEmpty(customerId) ||
                   String.Equals(bookingId, customerId, StringComparison.OrdinalIgnoreCase);
        }

        private static string ReadMovieTitle(object booking)
        {
            object movie = ReadObject(booking, "Movie", "BookedMovie");
            if (movie != null)
            {
                object title = ReadObject(movie, "Title", "Name");
                if (title != null) return Convert.ToString(title);
            }
            return Convert.ToString(ReadValue(booking, "MovieTitle", "Title"));
        }

        private static object GetStaticProperty(string typeName, string propertyName)
        {
            Type type = typeof(Home).Assembly.GetType("DSA_Project." + typeName);
            PropertyInfo property = type == null ? null :
                type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            return property == null ? null : property.GetValue(null, null);
        }

        private static object ReadObject(object source, params string[] names)
        {
            if (source == null) return null;
            Type type = source.GetType();
            foreach (string name in names)
            {
                PropertyInfo property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (property != null) return property.GetValue(source, null);
                FieldInfo field = type.GetField(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (field != null) return field.GetValue(source);
            }
            return null;
        }

        private static object ReadValue(object source, params string[] names)
        {
            object value = ReadObject(source, names);
            return value == null ? String.Empty : value;
        }
    }
}
