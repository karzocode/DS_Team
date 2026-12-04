using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            SetupBookingsTable();
            RefreshDashboard();
        }

        public void RefreshDashboard()
        {
            // Statistics are requested from the owning services. The fallbacks below
            // keep this screen compatible with the starter repository while other
            // owners finish their service methods.
            lblMoviesCount.Text = GetServiceCount(typeof(MovieService), "GetMovieCount",
                "GetAllMovies").ToString();
            lblBookingsCount.Text = GetServiceCount(typeof(BookingService), "GetBookingCount",
                "GetAllBookings", "GetBookings").ToString();
            lblTicketsSold.Text = GetServiceCount(typeof(BookingService), "GetTicketCount",
                "GetAllBookings", "GetBookings", true).ToString();

            Type seatServiceType = typeof(AdminDashboard).Assembly.GetType("DSA_Project.SeatService")
                ?? typeof(AdminDashboard).Assembly.GetType("DSA_project.SeatService");
            object available = seatServiceType == null ? null :
                InvokeServiceMethod(seatServiceType, "GetAvailableSeatCount");
            lblAvailableCount.Text = available == null ? "—" : Convert.ToString(available);

            LoadRecentBookings();
        }

        private void OverViewPic_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void MovieManagePic_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminMovieManagement());
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BookingHistory());
        }

        private void LogoutPic_Click(object sender, EventArgs e)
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

        public void SetupBookingsTable()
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
            dgvRecentBookings.Columns.Add("BookingID", "BookingID");
            dgvRecentBookings.Columns.Add("Movie", "Movie");
            dgvRecentBookings.Columns.Add("ShowTime", "ShowTime");
            dgvRecentBookings.Columns.Add("Seats", "Seats");
            dgvRecentBookings.Columns.Add("Total", "Total");
            dgvRecentBookings.Columns.Add("Status", "Status");
        }

        private void LoadRecentBookings()
        {
            dgvRecentBookings.Rows.Clear();
            List<object> bookings = GetAllBookingRecords();
            foreach (object booking in bookings.Take(5))
            {
                object movie = ReadObject(booking, "Movie", "BookedMovie");
                string title = movie == null
                    ? Convert.ToString(ReadValue(booking, "MovieTitle", "Title"))
                    : Convert.ToString(ReadValue(movie, "Title", "Name"));

                dgvRecentBookings.Rows.Add(
                    ReadValue(booking, "Id", "BookingId", "BookingID"),
                    title,
                    ReadValue(booking, "ShowTime", "Showtime", "Time"),
                    ReadValue(booking, "Seats", "SeatNames", "SelectedSeats"),
                    ReadValue(booking, "Total", "TotalPrice", "Amount"),
                    "Confirmed");
            }
        }

        private static List<object> GetAllBookingRecords()
        {
            foreach (string name in new[] { "GetAllBookings", "GetBookings", "GetRecentBookings" })
            {
                object result = InvokeServiceMethod(typeof(BookingService), name);
                IEnumerable items = result as IEnumerable;
                if (items == null || result is string) continue;
                List<object> records = new List<object>();
                foreach (object item in items) if (item != null) records.Add(item);
                return records;
            }
            return new List<object>();
        }

        private static int GetServiceCount(Type serviceType, string countMethod,
            string collectionMethod, bool countSeats = false)
        {
            object direct = InvokeServiceMethod(serviceType, countMethod);
            if (direct != null) return Convert.ToInt32(direct);

            object collection = InvokeServiceMethod(serviceType, collectionMethod);
            IEnumerable items = collection as IEnumerable;
            if (items == null || collection is string) return 0;

            int count = 0;
            foreach (object item in items)
            {
                if (item == null) continue;
                if (!countSeats) count++;
                else
                {
                    object seats = ReadValue(item, "Seats", "SeatNames", "SelectedSeats");
                    string seatText = Convert.ToString(seats);
                    count += String.IsNullOrWhiteSpace(seatText) ? 0 :
                        seatText.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Length;
                }
            }
            return count;
        }

        private static object InvokeServiceMethod(Type serviceType, string methodName)
        {
            MethodInfo method = serviceType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            if (method == null || method.GetParameters().Length != 0) return null;
            try { return method.Invoke(null, null); }
            catch { return null; }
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
