namespace WebTicketsSorteos.Models
{
    public class Ticket
    {
        public long Id { get; set; }                       // int8
        public DateTimeOffset? FechaCompra { get; set; }   // timestamptz
        public decimal? NumeroTicket { get; set; }         // numeric
    }
}

