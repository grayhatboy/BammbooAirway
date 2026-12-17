using BamnbooAirways.Entities;
using Microsoft.EntityFrameworkCore;

namespace BamnbooAirways.Data;

public sealed class VNAirportDbContext(DbContextOptions<VNAirportDbContext> options) : DbContext(options)
{
    public DbSet<AirlineUser> Users => Set<AirlineUser>();
    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<FlightFare> FlightFares => Set<FlightFare>();
    public DbSet<FlightSeat> FlightSeats => Set<FlightSeat>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<FlightChange> FlightChanges => Set<FlightChange>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<LoyaltyTransaction> LoyaltyTransactions => Set<LoyaltyTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VNAirportDbContext).Assembly);
    }
}
