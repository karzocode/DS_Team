namespace DSA_Project
{
    public class Seat
    {
        public int Row { get; set; }
        public int Column { get; set; }

        // 0 = Free, 1 = Booked, 2 = Selected
        public int Status { get; set; }

        public string Name { get; set; }

        public Seat()
        {
        }

        public Seat(string name, int row, int column)
        {
            Name = name;
            Row = row;
            Column = column;
        }
    }
}
