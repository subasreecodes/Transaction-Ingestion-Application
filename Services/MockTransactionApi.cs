using System.Text.Json;
using TransactionIngest.DTOs;

namespace TransactionIngest.Services
{
    public class MockTransactionApi
    {
        public async Task<List<TransactionDto>> GetTransactionsAsync()
        {
            var json = await File.ReadAllTextAsync("mock-transactions.json");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var transactions = JsonSerializer.Deserialize<List<TransactionDto>>(json);
            
            return transactions ?? new List<TransactionDto>();
        }
    }
}