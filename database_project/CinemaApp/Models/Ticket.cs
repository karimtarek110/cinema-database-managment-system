namespace CinemaApp.Models
{
    public class Ticket
    {
        public int TicketID { get; set; }     // PK (underlined in ER diagram)
        public decimal Price { get; set; }

        // FK — Issues relationship (Screening → Ticket, 1:N)
        public int ScreeningID { get; set; }
        public Screening? Screening { get; set; }

        public override string ToString() =>
            $"Ticket #{TicketID} | Screening: {ScreeningID} | Price: {Price:C}";
    }
}
