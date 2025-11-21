using Microsoft.EntityFrameworkCore;
using Payment.Api.Database.DbModels;

namespace Payment.Api.Database
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext() { }
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
        {
        }

        public DbSet<Payment.Api.Database.DbModels.Payment> Payments { get; set; }
        public DbSet<DailyReference> DailyReferences { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment.Api.Database.DbModels.Payment>().HasIndex(p => p.ClientRequestId).IsUnique();
            modelBuilder.Entity<DailyReference>().HasKey(dr => dr.RefDate);

            base.OnModelCreating(modelBuilder);
        }
    }
}
