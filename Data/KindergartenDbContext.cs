using Microsoft.EntityFrameworkCore;
using KindergartenApi.Models;

namespace KindergartenApi.Data
{
    public class KindergartenDbContext : DbContext
    {
        public KindergartenDbContext(DbContextOptions<KindergartenDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Kindergarten> Kindergartens => Set<Kindergarten>();
        public DbSet<ScheduleItem> ScheduleItems => Set<ScheduleItem>();
        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PaymentTransaction>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);
        }
    }
}
