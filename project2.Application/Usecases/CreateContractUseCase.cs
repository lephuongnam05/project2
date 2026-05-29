using project2.Application.Interfaces;
using project2.Domain.Entities;

namespace project2.Application.UseCases
{
    public class CreateContractUseCase
    {
        private readonly IContractRepository _contractRepository;

        // Bơm cái khuôn Database vào thông qua Constructor (Dependency Injection)
        public CreateContractUseCase(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        // Hàm thực thi chức năng tạo hợp đồng
        public async Task<Guid> ExecuteAsync(string contractNumber, string customerName, decimal value)
        {
            // 1. Gọi tầng Domain để khởi tạo một thực thể Hợp đồng và tự kiểm tra luật (giá trị > 0...)
            var newContract = new Contract(contractNumber, customerName, value);

            // 2. Ra lệnh cho Interface lưu xuống cơ sở dữ liệu (Database thật phía sau tự lo)
            await _contractRepository.AddAsync(newContract);

            // 3. Trả về ID của hợp đồng vừa tạo
            return newContract.Id;
        }
    }
}