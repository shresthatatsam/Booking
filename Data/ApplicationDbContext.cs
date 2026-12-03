using Booking.Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Booking.Api.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{

    public DbSet<PasswordResetOtp> PasswordResetOtps { get; set; }
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Court> Courts => Set<Court>();
    public DbSet<BookingCourt> BookingCourts => Set<BookingCourt>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Club>()
       .HasMany(c => c.Courts)
       .WithOne(c => c.Club)
       .HasForeignKey(c => c.ClubId)
       .IsRequired()
       .OnDelete(DeleteBehavior.Cascade);

        b.Entity<BookingCourt>()
        .Property(b => b.TotalPrice)
        .HasPrecision(18, 2);

        b.Entity<OpenMatch>()
            .Property(m => m.PricePerPlayer)
            .HasPrecision(18, 2);

        b.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.UserId)
                .IsRequired();

            entity.Property(x => x.TokenHash)
                .HasMaxLength(64)
                .IsRequired();

            entity.HasIndex(x => x.TokenHash)
                .IsUnique();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<Court>()
       .Property(x => x.PricePerHour)
       .HasPrecision(10, 2);

        b.Entity<BookingCourt>()
    .HasOne(b => b.User)
    .WithMany()
    .HasForeignKey(b => b.UserId)
    .OnDelete(DeleteBehavior.Restrict);

        b.Entity<BookingCourt>()
            .HasOne(b => b.Court)
            .WithMany()
            .HasForeignKey(b => b.CourtId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<OpenMatch>()
            .HasOne(m => m.Booking)
            .WithOne(b => b.OpenMatch)
            .HasForeignKey<OpenMatch>(m => m.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<OpenMatchParticipant>()
            .HasOne(p => p.OpenMatch)
            .WithMany(m => m.Participants)
            .HasForeignKey(p => p.OpenMatchId)
            .OnDelete(DeleteBehavior.NoAction);

        b.Entity<OpenMatchParticipant>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<OpenMatchParticipant>()
                .HasIndex(p => new
                {
                    p.OpenMatchId,
                    p.UserId
                })
                .IsUnique();


        b.Entity<PrivateBookingParticipant>()
                .HasOne(p => p.BookingCourt)
                .WithMany(b => b.Participants)
                .HasForeignKey(p => p.BookingCourtId)
                .OnDelete(DeleteBehavior.NoAction);

        b.Entity<PrivateBookingParticipant>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<PrivateBookingParticipant>()
            .Property(p => p.AmountToPay)
            .HasPrecision(10, 2);
    }
}
