using Microsoft.EntityFrameworkCore;
using UtilityManagementSystem.Models;

namespace UtilityManagementSystem.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Utility> Utilities { get; set; }
        public DbSet<Meter> Meters { get; set; }
        public DbSet<MeterReading> MeterReadings { get; set; }
        public DbSet<Tariff> Tariffs { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<UnpaidBillView> UnpaidBills { get; set; }
        public DbSet<Defaulter> Defaulters { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>()
                .ToTable("Payments", tb => tb.HasTrigger("trg_UpdateBillStatus"));

            modelBuilder.Entity<UnpaidBillView>()
                .HasNoKey()
                .ToView("vw_UnpaidBills");

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Defaulter>().HasNoKey();

        }

    }
}
