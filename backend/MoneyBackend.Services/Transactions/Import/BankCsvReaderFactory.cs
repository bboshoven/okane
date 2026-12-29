using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MoneyBackend.Services.Transactions.Import
{
    public class BankCsvReaderFactory
    {
        private readonly Dictionary<string, IBankCsvReader> _readers;

        public BankCsvReaderFactory(IEnumerable<IBankCsvReader> readers)
        {
            _readers = readers.ToDictionary(reader => reader.Bank, StringComparer.OrdinalIgnoreCase);
        }

        public IBankCsvReader GetReader(string bank)
        {
            if (!_readers.TryGetValue(bank, out var reader))
            {
                throw new InvalidDataException("Unsupported bank.");
            }
            return reader;
        }
    }
}
