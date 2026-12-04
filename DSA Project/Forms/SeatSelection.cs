using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class SeatSelection : Form
    {
        private readonly byte[,] seatMap = new byte[SeatArray.Rows, SeatArray.Columns];
        private readonly Dictionary<string, Button> seatButtons = new Dictionary<string, Button>();
        private readonly List<string> selectedSeatNames = new List<string>();
        private readonly UndoStack<Seat> selectedSeats = new UndoStack<Seat>();
        private readonly Movie movie;

        public SeatSelection()
            : this(MovieService.SelectedMovie)
        {
        }

        public SeatSelection(Movie movie)
        {
            InitializeComponent();
            this.movie = movie;
        }

        private void SeatSelection_Load(object sender, EventArgs e)
        {
            if (movie == null)
            {
                MessageBox.Show(this, "Select a movie before choosing seats.", "Seat selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            GenerateSeats();
            UpdateSummaryLabel();
        }

        private void GenerateSeats()
        {
            seatButtons.Clear();
            pnlSeats.Controls.Clear();

            for (int row = 0; row < SeatArray.Rows; row++)
            {
                for (int column = 0; column < SeatArray.Columns; column++)
                {
                    byte status = SeatService.GetStatus(movie, row, column);
                    seatMap[row, column] = status;

                    string seatName = ((char)('A' + row)).ToString() + (column + 1);
                    Button button = new Button
                    {
                        Name = "btn" + seatName,
                        Text = seatName,
                        Tag = seatName,
                        Width = 70,
                        Height = 45,
                        Left = column * 80,
                        Top = row * 55
                    };
                    button.Click += Seat_Click;

                    seatButtons.Add(seatName, button);
                    UpdateSeatButton(button, status);
                    pnlSeats.Controls.Add(button);
                }
            }
        }

        private void Seat_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
                return;

            string seatName = button.Tag.ToString();
            int row;
            int column;
            if (!TryGetPosition(seatName, out row, out column) || seatMap[row, column] == 1)
                return;

            if (seatMap[row, column] == 0)
            {
                seatMap[row, column] = 2;
                selectedSeatNames.Add(seatName);
                selectedSeats.Push(new Seat(seatName, row, column));
            }
            else
            {
                seatMap[row, column] = 0;
                selectedSeatNames.Remove(seatName);
                RebuildUndoStack();
            }

            UpdateSeatButton(button, seatMap[row, column]);
            UpdateSummaryLabel();
        }

        private void picUndo_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
                return;

            Seat lastSeat = selectedSeats.Pop();
            seatMap[lastSeat.Row, lastSeat.Column] = 0;
            selectedSeatNames.Remove(lastSeat.Name);
            UpdateSeatButton(seatButtons[lastSeat.Name], 0);
            UpdateSummaryLabel();
        }

        private void RebuildUndoStack()
        {
            selectedSeats.Clear();
            foreach (string seatName in selectedSeatNames)
            {
                int row;
                int column;
                if (TryGetPosition(seatName, out row, out column))
                    selectedSeats.Push(new Seat(seatName, row, column));
            }
        }

        private void UpdateSummaryLabel()
        {
            lblSummary.Text = selectedSeatNames.Count == 0
                ? "Selected Seats: None"
                : "Selected Seats: " + string.Join(", ", selectedSeatNames) +
                  "   |   Count: " + selectedSeatNames.Count;
        }

        private void picCheckout_Click(object sender, EventArgs e)
        {
            if (selectedSeatNames.Count == 0)
            {
                MessageBox.Show(this, "Please select at least one seat.", "Seat Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MyBookingForm bookingForm = new MyBookingForm(
                movie,
                string.Join(", ", selectedSeatNames)))
            {
                if (bookingForm.ShowDialog(this) == DialogResult.OK)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }

        private void picBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static bool TryGetPosition(string seatName, out int row, out int column)
        {
            row = -1;
            column = -1;
            if (string.IsNullOrWhiteSpace(seatName))
                return false;

            string name = seatName.Trim().ToUpperInvariant();
            if (name.Length < 2 || name[0] < 'A' || name[0] >= 'A' + SeatArray.Rows)
                return false;

            int seatNumber;
            if (!int.TryParse(name.Substring(1), out seatNumber) ||
                seatNumber < 1 || seatNumber > SeatArray.Columns)
                return false;

            row = name[0] - 'A';
            column = seatNumber - 1;
            return true;
        }

        private static void UpdateSeatButton(Button button, byte status)
        {
            if (status == 0)
            {
                button.Text = button.Tag.ToString();
                button.Enabled = true;
                button.BackColor = SystemColors.Control;
            }
            else if (status == 1)
            {
                button.Text = button.Tag + Environment.NewLine + "Booked";
                button.Enabled = false;
                button.BackColor = Color.IndianRed;
            }
            else if (status == 2)
            {
                button.Text = button.Tag + Environment.NewLine + "Selected";
                button.Enabled = true;
                button.BackColor = Color.LightGreen;
            }
        }
    }
}
