using Microsoft.EntityFrameworkCore;
using GabinetStomatologiczny.Models;

namespace GabinetStomatologiczny.Data
{
    public class GabinetContext : DbContext
    {
        public GabinetContext(DbContextOptions<GabinetContext> options) : base(options)
        {
        }

        public DbSet<Pacjent> Pacjenci { get; set; }
        public DbSet<Lekarz> Lekarze { get; set; }
        public DbSet<Usluga> Uslugi { get; set; }
        public DbSet<Wizyta> Wizyty { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Wizyta>()
                .HasOne(w => w.Pacjent)
                .WithMany(p => p.Wizyty)
                .HasForeignKey(w => w.PacjentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Wizyta>()
                .HasOne(w => w.Lekarz)
                .WithMany(l => l.Wizyty)
                .HasForeignKey(w => w.LekarzId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Wizyta>()
                .HasOne(w => w.Usluga)
                .WithMany(u => u.Wizyty)
                .HasForeignKey(w => w.UslugaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<AppUser>()
                .HasOne(u => u.Pacjent)
                .WithMany()
                .HasForeignKey(u => u.PacjentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AppUser>()
                .HasOne(u => u.Lekarz)
                .WithMany()
                .HasForeignKey(u => u.LekarzId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
