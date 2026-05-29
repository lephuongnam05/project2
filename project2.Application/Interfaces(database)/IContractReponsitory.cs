using project2.Domain.Entities;

namespace project2.Application.Interfaces
{
    public interface IContractRepository
    {
        Task<Contract> GetByIdAsync(Guid id);
        Task AddAsync(Contract contract);
        Task UpdateAsync(Contract contract);
    }
}