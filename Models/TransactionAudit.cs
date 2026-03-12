// transaction changes tracking record in the db
namespace TransactionIngest.Models
{
    public class TransactionAudit
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public string ChangeType { get; set; }
        public string FieldName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public DateTime ChangeDateTime { get; set; }
        
    }
}