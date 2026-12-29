using System.Text;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Persistence.Entities;
using MoneyBackend.Services.Common;
using MoneyBackend.Services.Models.Transactions;
using MoneyBackend.Services.Repositories;
using MoneyBackend.Services.Transactions.Import;
using NodaTime;

// Run against a disposable, empty PostgreSQL database.
var options = new DbContextOptionsBuilder<MoneyDbContext>()
    .UseNpgsql(args.Single(), o => o.UseNodaTime()).Options;
await using var db = new MoneyDbContext(options);
if (!await db.Database.EnsureCreatedAsync())
{
    throw new Exception("Expected an empty test database.");
}
var environment = new MoneyBackend.Persistence.Entities.Environment { User = new User { Id = Guid.NewGuid() } };
db.Account.Add(new Account { Environment = environment, Number = "NL00 RABO 123" });
await db.SaveChangesAsync();
var user = new ApiUserContext { EnvironmentId = environment.Id, UserId = environment.UserId };
var factory = new BankCsvReaderFactory([new RabobankCsvReader()]);
if (factory.GetReader("RaBoBaNk") is not RabobankCsvReader)
{
    throw new Exception("Incorrect bank reader.");
}
try
{
    factory.GetReader("unknown");
    throw new Exception("Accepted unsupported bank.");
}
catch (InvalidDataException)
{
}
var service = new TransactionImportService(
    db,
    user,
    new AccountRepository(db, user),
    new TransactionRepository(db, user),
    factory);

const string header = """
"IBAN/BBAN","Munt","BIC","Volgnr","Datum","Rentedatum","Bedrag","Saldo na trn","Tegenrekening IBAN/BBAN","Naam tegenpartij","Naam uiteindelijke partij","Naam initiërende partij","BIC tegenpartij","Code","Batch ID","Transactiereferentie","Machtigingskenmerk","Incassant ID","Betalingskenmerk","Omschrijving-1","Omschrijving-2","Omschrijving-3","Reden retour","Oorspr bedrag","Oorspr munt","Koers"
""";
const string debit = """"
"NL00RABO123","EUR","","001","2026-01-02","","-12,34","","NL00TEST","Café, BV","","","","","","","","","","Lunch","table ""A""","","","","",""
"""";
var credit = debit.Replace("001", "002").Replace("-12,34", "+10,00");

async Task<TransactionImportResultModel> Import(string rows, Encoding encoding)
{
    using var file = new MemoryStream(encoding.GetBytes(header + "\r\n" + rows));
    return await service.ImportAsync("rabobank", file, default);
}

foreach (var bad in new[] { "broken", credit.Replace("EUR", "USD"), credit.Replace("NL00RABO123", "UNKNOWN"),
    credit.Replace("+10,00", "1.000"), credit.Replace("002", "001"), credit.Replace("2026-01-02", "invalid") })
{
    try
    {
        await Import(debit + "\n" + bad, Encoding.UTF8);
        throw new Exception("Accepted invalid file.");
    }
    catch (InvalidDataException)
    {
    }
}
if (await db.Transaction.AnyAsync()) throw new Exception("Partial import.");
if (await Import(debit + "\n" + debit, Encoding.Latin1) is not { Imported: 1, Skipped: 1 } ||
    await Import(debit + "\n" + credit, Encoding.UTF8) is not { Imported: 1, Skipped: 1 })
{
    throw new Exception("Unexpected counts.");
}
db.ChangeTracker.Clear();
var rows = await db.Transaction.OrderBy(t => t.Amount).ToListAsync();
if (rows.Count != 2 || rows[0].Amount != -12.34m || rows[1].Amount != 10m ||
    rows[0].At != new LocalDate(2026, 1, 2) || rows[0].DestinationAccountNumber != "NL00TEST" ||
    rows[0].Description != "Café, BV Lunch table \"A\"")
{
    throw new Exception("Incorrect mapping.");
}
Console.WriteLine("Import checks passed.");
