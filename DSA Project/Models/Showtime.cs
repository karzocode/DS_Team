namespace DSA_Project
{
    public class Showtime
    {
        public string Id { get; set; }
        public string Time { get; set; }
        public string Hall { get; set; }
        public decimal TicketPrice { get; set; }

        public string DisplayText
        {
            get
            {
                return Time + " - " + Hall;
            }
        }
    }
}
