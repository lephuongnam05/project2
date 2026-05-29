namespace project2.Domain.Entities
{
    public class Contract
    {
        // Các thuộc tính cơ bản của một Hợp đồng trên Dashboard
        public Guid Id { get; private set; }
        public string ContractNumber { get; private set; }
        public string CustomerName { get; private set; }
        public decimal Value { get; private set; }
        public string Status { get; private set; } // Ví dụ: Draft, Approved, Cancelled
        public DateTime CreatedAt { get; private set; }

        // Khởi tạo một hợp đồng mới khi tạo từ giao diện
        public Contract(string contractNumber, string customerName, decimal value)
        {
            if (string.IsNullOrWhiteSpace(contractNumber))
                throw new ArgumentException("Số hợp đồng không được để trống.");

            if (value <= 0)
                throw new ArgumentException("Giá trị hợp đồng phải lớn hơn 0.");

            Id = Guid.NewGuid();
            ContractNumber = contractNumber;
            CustomerName = customerName;
            Value = value;
            Status = "Draft"; // Mặc định vừa tạo sẽ là bản Nháp
            CreatedAt = DateTime.UtcNow;
        }

        // Quy tắc nghiệp vụ (Business Rule): Chỉ Duyệt khi hợp đồng đang ở trạng thái Nháp
        public void Approve()
        {
            if (Status != "Draft")
                throw new InvalidOperationException("Chỉ có hợp đồng Nháp mới được phép duyệt.");

            Status = "Approved";
        }
    }
}