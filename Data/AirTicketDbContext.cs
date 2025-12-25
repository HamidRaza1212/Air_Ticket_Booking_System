using Air_Ticket_Booking_System.Models;
using Microsoft.EntityFrameworkCore;
namespace Air_Ticket_Booking_System.Data
{
    public class AirTicketDbContext : DbContext
    {
        public AirTicketDbContext(DbContextOptions<AirTicketDbContext> options) : base(options) { }
        public DbSet<Flight> Flights { get; set; }
    }
}
