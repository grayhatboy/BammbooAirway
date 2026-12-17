using BamnbooAirways.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BamnbooAirways.Configurations;

internal sealed class AirlineUserConfiguration : IEntityTypeConfiguration<AirlineUser>
{
    public void Configure(EntityTypeBuilder<AirlineUser> entity)
    {
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => x.Email).IsUnique();
        entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
        entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
        entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        entity.Property(x => x.SkyMiles).HasDefaultValue(0);
    }
}

internal sealed class AirportConfiguration : IEntityTypeConfiguration<Airport>
{
    public void Configure(EntityTypeBuilder<Airport> entity)
    {
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => x.Code).IsUnique();
        entity.Property(x => x.Code).HasMaxLength(3).IsRequired();
        entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
        entity.Property(x => x.City).HasMaxLength(120).IsRequired();
        entity.Property(x => x.Country).HasMaxLength(120).IsRequired();
    }
}

internal sealed class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> entity)
    {
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => x.FlightNumber);
        entity.Property(x => x.FlightNumber).HasMaxLength(20).IsRequired();
        entity.HasOne(x => x.OriginAirport).WithMany(x => x.DepartingFlights)
            .HasForeignKey(x => x.OriginAirportId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.DestinationAirport).WithMany(x => x.ArrivingFlights)
            .HasForeignKey(x => x.DestinationAirportId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FlightFareConfiguration : IEntityTypeConfiguration<FlightFare>
{
    public void Configure(EntityTypeBuilder<FlightFare> entity)
    {
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => new { x.FlightId, x.Class }).IsUnique();
        entity.Property(x => x.Class).HasConversion<string>().HasMaxLength(30);
        entity.Property(x => x.Price).HasPrecision(18, 2);
        entity.HasOne(x => x.Flight).WithMany(x => x.Fares).HasForeignKey(x => x.FlightId);
    }
}

internal sealed class FlightSeatConfiguration : IEntityTypeConfiguration<FlightSeat>
{
    public void Configure(EntityTypeBuilder<FlightSeat> entity)
    {
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => new { x.FlightId, x.SeatNumber }).IsUnique();
        entity.Property(x => x.SeatNumber).HasMaxLength(10).IsRequired();
        entity.Property(x => x.Class).HasConversion<string>().HasMaxLength(30);
        entity.HasOne(x => x.Flight).WithMany(x => x.Seats).HasForeignKey(x => x.FlightId);
    }
}

internal sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> entity)
    {
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => x.BookingReference).IsUnique();
        entity.Property(x => x.BookingReference).HasMaxLength(20).IsRequired();
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
        entity.HasOne(x => x.User).WithMany(x => x.Bookings).HasForeignKey(x => x.UserId);
        entity.HasOne(x => x.Flight).WithMany().HasForeignKey(x => x.FlightId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> entity)
    {
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => x.TicketNumber).IsUnique();
        entity.Property(x => x.TicketNumber).HasMaxLength(30).IsRequired();
        entity.Property(x => x.Price).HasPrecision(18, 2);
        entity.HasOne(x => x.Booking).WithMany(x => x.Tickets).HasForeignKey(x => x.BookingId);
        entity.HasOne(x => x.FlightSeat).WithMany().HasForeignKey(x => x.FlightSeatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FlightChangeConfiguration : IEntityTypeConfiguration<FlightChange>
{
    public void Configure(EntityTypeBuilder<FlightChange> entity)
    {
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Reason).HasMaxLength(500);
        entity.HasOne(x => x.Booking).WithMany(x => x.FlightChanges).HasForeignKey(x => x.BookingId);
        entity.HasOne<Flight>().WithMany().HasForeignKey(x => x.OldFlightId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Flight>().WithMany().HasForeignKey(x => x.NewFlightId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> entity)
    {
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Amount).HasPrecision(18, 2);
        entity.Property(x => x.Reason).HasMaxLength(500);
        entity.HasOne(x => x.Booking).WithMany(x => x.Refunds).HasForeignKey(x => x.BookingId);
    }
}

internal sealed class LoyaltyTransactionConfiguration : IEntityTypeConfiguration<LoyaltyTransaction>
{
    public void Configure(EntityTypeBuilder<LoyaltyTransaction> entity)
    {
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        entity.Property(x => x.Description).HasMaxLength(500);
        entity.HasOne(x => x.User).WithMany(x => x.LoyaltyTransactions).HasForeignKey(x => x.UserId);
    }
}
