using Microsoft.EntityFrameworkCore;
using TransactionIngest.Data;
using TransactionIngest.Services;
using Xunit;

public class TransactionServiceTests
{
    private AppDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task RunAsync_Should_Insert_Transactions()
    {
        var context = GetDbContext();
        var service = new TransactionService(context);

        await service.RunAsync();

        var transactions = context.Transactions.ToList();

        Assert.True(transactions.Count > 0);
    }
    [Fact]
    public async Task RunAsync_Should_Not_Create_Duplicates()
    {
        var context = GetDbContext();
        var service = new TransactionService(context);

        await service.RunAsync();
        await service.RunAsync();

        var transactions = context.Transactions.ToList();
        var distinctIds = transactions.Select(t => t.TransactionId).Distinct().Count();

        Assert.Equal(distinctIds, transactions.Count);
    }
}