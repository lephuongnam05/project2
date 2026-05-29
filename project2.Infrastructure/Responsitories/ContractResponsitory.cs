using Microsoft.EntityFrameworkCore;
using project2.Application.Interfaces;
using project2.Domain.Entities;
using project2.Infrastructure.Data;

namespace project2.Infrastructure.Repositories
{
    // Class này kế thừa Interface ở tầng Application để viết code chạy thật
    public class ContractRepository : IContractRepository
    {
        private readonly AppDbContext _context;

        public ContractRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Contract> GetByIdAsync(Guid id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null)
                throw new KeyNotFoundException($"Contract with Id '{id}' was not found.");
            return contract;
        }

        public async Task AddAsync(Contract contract)
        {
            await _context.Contracts.AddAsync(contract);
            await _context.SaveChangesAsync(); // Lưu thật vào SQL Server
        }

        public async Task UpdateAsync(Contract contract)
        {
            _context.Contracts.Update(contract);
            await _context.SaveChangesAsync();
        }
    }
}