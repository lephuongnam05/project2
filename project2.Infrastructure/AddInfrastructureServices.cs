using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using project2.Application.Interfaces;
using project2.Infrastructure.Data;
using project2.Infrastructure.Repositories;

namespace project2.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Cấu hình DbContext kết nối tới SQL Server (Lấy chuỗi kết nối từ appsettings.json)
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // 2. Đăng ký Đảo ngược phụ thuộc (Dependency Injection) cho Repository
            // Mỗi khi hệ thống yêu cầu khuôn 'IContractRepository', hãy đưa class 'ContractRepository' ra chạy
            services.AddScoped<IContractRepository, ContractRepository>();

            return services;
        }
    }
}