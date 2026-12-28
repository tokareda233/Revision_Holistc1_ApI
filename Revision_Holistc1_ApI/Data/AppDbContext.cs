using Microsoft.EntityFrameworkCore;
using Revision_Holistc1_ApI.Models;

namespace Revision_Holistc1_ApI.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Guest> Guests { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Guest_Staff> Guest_Staffs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Guest_Staff>()
                .HasIndex(gs => new { gs.GuestId, gs.StaffId }).IsUnique(true);

            modelBuilder.Entity<Guest_Staff>()
                .HasOne(gs => gs.Guest)
                .WithMany(g => g.Guest_Staffs)
                .HasForeignKey(gs => gs.GuestId);

            modelBuilder.Entity<Guest_Staff>()
                .HasOne(gs => gs.Staff)
                .WithMany(s => s.Guest_Staffs)
                .HasForeignKey(gs => gs.StaffId);

            modelBuilder.Entity<Guest>()
                .HasOne(g => g.Room)
                .WithOne(r => r.Guest)
                .HasForeignKey<Room>(r => r.GuestId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Staff>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Staffs)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        }
}
