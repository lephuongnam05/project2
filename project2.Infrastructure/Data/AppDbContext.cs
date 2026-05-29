using Microsoft.EntityFrameworkCore;
using project2.Domain.Entities;

namespace project2.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Định nghĩa bảng Contracts trong Database từ Thực thể Contract ở tầng Domain
        public DbSet<Contract> Contracts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Đây là nơi cấu hình Database (Fluent API) Fluent định nghĩa cho bảng.
            // Đúng chuẩn Clean Architecture: Lớp Domain không bị dính mã DB, mã DB nằm hết ở đây!
            modelBuilder.Entity<Contract>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ContractNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Value).HasColumnType("decimal(18,2)");
            });
        }
    }
}