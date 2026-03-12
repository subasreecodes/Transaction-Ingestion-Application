// transaction record in the db
namespace TransactionIngest.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public string CardNumberLastFour { get; set; }
        public string CardHash { get; set; }
        public string LocationCode { get; set; }
        public string ProductName { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionTime { get; set; }
        public string Status { get; set; } = "ACTIVE";
        public DateTime UpdatedDateTime { get; set; }

    }
}
