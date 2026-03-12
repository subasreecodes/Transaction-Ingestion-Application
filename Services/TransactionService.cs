using TransactionIngest.Data;
using TransactionIngest.Models;
using TransactionIngest.DTOs;
using TransactionIngest.Utils;

namespace TransactionIngest.Services
{
    public class TransactionService
    {
        private readonly AppDbContext _context;
        public TransactionService(AppDbContext context)
        {
            _context = context;
        }
        public async Task RunAsync()
        {
            Console.WriteLine("Starting the Transaction ingestion process");

            //TODO
            //1.fetch transaction
            //2.compare with db
            //3.insert/update/revoke
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try{
                var api = new MockTransactionApi();
                var transactions = await api.GetTransactionsAsync();
                Console.WriteLine($"Fetched {transactions.Count} transactions");

                var snapshotIds = new HashSet<int>();

                foreach (var dto in transactions)
                {
                    snapshotIds.Add(dto.TransactionId);
                    await ProcessTransaction(dto);
                }
                await HandleRevocations(snapshotIds);
                await FinalizeOldTransaction();

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();
                Console.WriteLine("Transaction Ingestion Done");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await dbTransaction.RollbackAsync();
            }

        }
        private async Task ProcessTransaction(TransactionDto dto)
        {
            var existing = _context.Transactions.FirstOrDefault(t => t.TransactionId == dto.TransactionId);

            if (existing == null)
            {
                await InsertTransaction(dto);
            }
            else
            {
                await UpdateTransaction(existing, dto);
            }
        }
        private async Task InsertTransaction(TransactionDto dto)
        {
            var transaction = new Transaction
            {
                TransactionId = dto.TransactionId,
                CardNumberLastFour = dto.CardNumber.Substring(dto.CardNumber.Length - 4),
                CardHash = SecurityHelper.HashCard(dto.CardNumber),
                LocationCode = dto.LocationCode,
                ProductName = dto.ProductName,
                Amount = dto.Amount,
                TransactionTime = dto.Timestamp,
                UpdatedDateTime = DateTime.UtcNow,
                Status = "ACTIVE"
            };
            _context.Transactions.Add(transaction);

            var audit = new TransactionAudit
            {
                TransactionId = dto.TransactionId,
                ChangeType = "INSERT",
                FieldName = "ALL",
                OldValue = "",
                NewValue = "NEW RECORD",
                ChangeDateTime = DateTime.UtcNow
            };
            _context.TransactionAudits.Add(audit);
            await Task.CompletedTask;
        }
        private async Task UpdateTransaction(Transaction existing, TransactionDto dto)
        {
            if(existing.Amount != dto.Amount)
            {
                AddAudit(existing.TransactionId, "UPDATE", "Amount",existing.Amount.ToString(),dto.Amount.ToString());
                existing.Amount = dto.Amount;
            }
            if (existing.ProductName != dto.ProductName)
            {
                AddAudit(existing.TransactionId, "UPDATE", "ProductName",existing.ProductName, dto.ProductName);
                existing.ProductName = dto.ProductName;
            }
            if (existing.LocationCode != dto.LocationCode)
            {
                AddAudit(existing.TransactionId, "UPDATE", "LocationCode",existing.LocationCode, dto.LocationCode);
                existing.LocationCode = dto.LocationCode;
            }
            existing.UpdatedDateTime = DateTime.UtcNow;
            await Task.CompletedTask;
        }
        private void AddAudit
        (
            int transactionId,
            string changeType,
            string field,
            string oldValue,
            string newValue
        )
        {
            var audit = new TransactionAudit
            {
                TransactionId = transactionId,
                ChangeType = changeType,
                FieldName = field,
                OldValue = oldValue,
                NewValue = newValue,
                ChangeDateTime = DateTime.UtcNow
            };
            _context.TransactionAudits.Add(audit);
        }
        private async Task HandleRevocations(HashSet<int> snapshotIds)
        {
            var cutoffTime = DateTime.UtcNow.AddHours(-24);
            var activeTransactions = _context.Transactions.Where(t => t.TransactionTime >= cutoffTime && t.Status == "ACTIVE").ToList();

            foreach (var transaction in activeTransactions)
            {
                if (!snapshotIds.Contains(transaction.TransactionId))
                {
                    transaction.Status = "REVOKED";
                    transaction.UpdatedDateTime = DateTime.UtcNow;

                    AddAudit(
                        transaction.TransactionId,
                        "REVOKE",
                        "Status",
                        "ACTIVE",
                        "REVOKED"
                    );
                }
            }
            await Task.CompletedTask;
        }
        private async Task FinalizeOldTransaction()
        {
            var cutoffTime = DateTime.UtcNow.AddHours(-24);

            var oldTransactions = _context.Transactions.Where(t => t.TransactionTime < cutoffTime && t.Status == "ACTIVE").ToList();

            foreach (var transaction in oldTransactions)
            {
                transaction.Status = "FINALIZED";
                transaction.UpdatedDateTime = DateTime.UtcNow;

                AddAudit(
                    transaction.TransactionId,
                    "FINALIZE",
                    "Status",
                    "ACTIVE",
                    "FINALIZED"
                );
            }
            await Task.CompletedTask;
        } 
    }
}
