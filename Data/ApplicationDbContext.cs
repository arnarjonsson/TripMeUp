using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Models;

namespace TripMeUp.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripMember> TripMembers => Set<TripMember>();
    public DbSet<TripInvite> TripInvites => Set<TripInvite>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<RentalCar> RentalCars => Set<RentalCar>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseSplit> ExpenseSplits => Set<ExpenseSplit>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Trip>(e =>
        {
            e.HasOne(t => t.Owner)
             .WithMany(u => u.OwnedTrips)
             .HasForeignKey(t => t.OwnerId)
             .OnDelete(DeleteBehavior.Restrict);

            // Unique index on Slug — filtered to exclude NULLs (existing trips without slugs)
            e.HasIndex(t => t.Slug)
             .IsUnique()
             .HasFilter("[Slug] IS NOT NULL");
        });

        builder.Entity<TripMember>(e =>
        {
            e.HasOne(m => m.Trip)
             .WithMany(t => t.Members)
             .HasForeignKey(m => m.TripId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(m => m.User)
             .WithMany(u => u.TripMemberships)
             .HasForeignKey(m => m.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(m => new { m.TripId, m.UserId }).IsUnique();
        });

        builder.Entity<TripInvite>(e =>
        {
            e.HasOne(i => i.Trip)
             .WithMany(t => t.Invites)
             .HasForeignKey(i => i.TripId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(i => i.Token).IsUnique();
        });

        builder.Entity<Expense>(e =>
        {
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Trip)
             .WithMany(t => t.Expenses)
             .HasForeignKey(x => x.TripId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.PaidBy)
             .WithMany()
             .HasForeignKey(x => x.PaidById)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ExpenseSplit>(e =>
        {
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Expense)
             .WithMany(ex => ex.Splits)
             .HasForeignKey(x => x.ExpenseId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.User)
             .WithMany()
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Flight>(e =>
        {
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Trip)
             .WithMany(t => t.Flights)
             .HasForeignKey(x => x.TripId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.AddedBy)
             .WithMany()
             .HasForeignKey(x => x.AddedById)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Hotel>(e =>
        {
            e.Property(x => x.PricePerNight).HasColumnType("decimal(18,2)");
            e.Ignore(x => x.TotalNights);
            e.Ignore(x => x.TotalPrice);

            e.HasOne(x => x.Trip)
             .WithMany(t => t.Hotels)
             .HasForeignKey(x => x.TripId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.AddedBy)
             .WithMany()
             .HasForeignKey(x => x.AddedById)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Activity>(e =>
        {
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Trip)
             .WithMany(t => t.Activities)
             .HasForeignKey(x => x.TripId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.AddedBy)
             .WithMany()
             .HasForeignKey(x => x.AddedById)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RentalCar>(e =>
        {
            e.Property(x => x.PricePerDay).HasColumnType("decimal(18,2)");
            e.Ignore(x => x.TotalDays);
            e.Ignore(x => x.TotalPrice);

            e.HasOne(x => x.Trip)
             .WithMany(t => t.RentalCars)
             .HasForeignKey(x => x.TripId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.AddedBy)
             .WithMany()
             .HasForeignKey(x => x.AddedById)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
