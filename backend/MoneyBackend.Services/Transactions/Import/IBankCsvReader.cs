using System.Collections.Generic;
using System.IO;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Services.Transactions.Import
{
    public interface IBankCsvReader
    {
        string Bank { get; }

        IEnumerable<BankEntryModel> Read(Stream file);
    }
}
