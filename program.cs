//getting started program 
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TransactionIngest.Data;
using TransactionIngest.Services;

var configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false).Build();

//read the connection string
var connectionString = configuration.GetConnectionString("DefaultConnection");

var dbOptions = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connectionString).Options;

using var context = new AppDbContext(dbOptions);

//automated table creation
context.Database.EnsureCreated();
var service = new TransactionService(context);

await service.RunAsync();