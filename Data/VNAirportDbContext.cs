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
        modelBuilder.Entity<AirlineUser>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.SkyMiles).HasDefaultValue(0);
        });

        modelBuilder.Entity<Airport>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Code).HasMaxLength(3).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.City).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Country).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<Flight>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.FlightNumber);
            entity.Property(x => x.FlightNumber).HasMaxLength(20).IsRequired();
            entity.HasOne(x => x.OriginAirport).WithMany(x => x.DepartingFlights)
                .HasForeignKey(x => x.OriginAirportId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.DestinationAirport).WithMany(x => x.ArrivingFlights)
                .HasForeignKey(x => x.DestinationAirportId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FlightFare>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.FlightId, x.Class }).IsUnique();
            entity.Property(x => x.Class).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasOne(x => x.Flight).WithMany(x => x.Fares).HasForeignKey(x => x.FlightId);
        });

        modelBuilder.Entity<FlightSeat>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.FlightId, x.SeatNumber }).IsUnique();
            entity.Property(x => x.SeatNumber).HasMaxLength(10).IsRequired();
            entity.Property(x => x.Class).HasConversion<string>().HasMaxLength(30);
            entity.HasOne(x => x.Flight).WithMany(x => x.Seats).HasForeignKey(x => x.FlightId);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.BookingReference).IsUnique();
            entity.Property(x => x.BookingReference).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.HasOne(x => x.User).WithMany(x => x.Bookings).HasForeignKey(x => x.UserId);
            entity.HasOne(x => x.Flight).WithMany().HasForeignKey(x => x.FlightId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.TicketNumber).IsUnique();
            entity.Property(x => x.TicketNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasOne(x => x.Booking).WithMany(x => x.Tickets).HasForeignKey(x => x.BookingId);
            entity.HasOne(x => x.FlightSeat).WithMany().HasForeignKey(x => x.FlightSeatId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FlightChange>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Reason).HasMaxLength(500);
            entity.HasOne(x => x.Booking).WithMany(x => x.FlightChanges).HasForeignKey(x => x.BookingId);
            entity.HasOne<Flight>().WithMany().HasForeignKey(x => x.OldFlightId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Flight>().WithMany().HasForeignKey(x => x.NewFlightId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Refund>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Reason).HasMaxLength(500);
            entity.HasOne(x => x.Booking).WithMany(x => x.Refunds).HasForeignKey(x => x.BookingId);
        });

        modelBuilder.Entity<LoyaltyTransaction>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.HasOne(x => x.User).WithMany(x => x.LoyaltyTransactions).HasForeignKey(x => x.UserId);
        });
    }
}
