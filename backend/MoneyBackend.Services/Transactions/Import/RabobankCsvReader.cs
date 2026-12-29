using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;
using NodaTime.Text;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Services.Transactions.Import
{
    public class RabobankCsvReader : IBankCsvReader
    {
        private static readonly string[] RequiredColumns =
        {
            "IBAN/BBAN", "Munt", "Volgnr", "Datum", "Bedrag", "Tegenrekening IBAN/BBAN",
            "Naam tegenpartij", "Omschrijving-1", "Omschrijving-2", "Omschrijving-3"
        };

        public string Bank => "rabobank";

        public IEnumerable<BankEntryModel> Read(Stream file)
        {
            using var buffer = new MemoryStream();
            file.CopyTo(buffer);
            var bytes = buffer.ToArray();
            string text;
            try
            {
                text = new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                text = CodePagesEncodingProvider.Instance.GetEncoding(1252)!.GetString(bytes);
            }

            using var csv = new TextFieldParser(new StringReader(text.TrimStart('\uFEFF')));
            csv.SetDelimiters(",");
            var header = ReadFields(csv);
            if (header == null || RequiredColumns.Any(name => header.Count(h => h == name) != 1))
            {
                throw new InvalidDataException("Expected a Rabobank CSV Transacties header.");
            }

            var columns = RequiredColumns.ToDictionary(name => name, name => Array.IndexOf(header, name));
            while (!csv.EndOfData)
            {
                var line = csv.LineNumber;
                var fields = ReadFields(csv);
                if (fields == null || fields.Length != header.Length || fields.Any(f => f.Contains('\0')))
                {
                    throw new InvalidDataException($"Invalid CSV record at line {line}.");
                }

                string Get(string name) => fields[columns[name]].Trim();
                var date = LocalDatePattern.Iso.Parse(Get("Datum"));
                var amount = Get("Bedrag");
                if (Get("Munt") != "EUR")
                {
                    throw new InvalidDataException($"Only EUR accounts are supported (line {line}).");
                }
                if (!date.Success || Get("IBAN/BBAN").Length == 0 || !Regex.IsMatch(Get("Volgnr"), @"\A[0-9]+\z") ||
                    !Regex.IsMatch(amount, @"\A[+-]?[0-9]+(,[0-9]{1,2})?\z") ||
                    !decimal.TryParse(amount.Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out var value))
                {
                    throw new InvalidDataException($"Invalid account, sequence number, date or amount at line {line}.");
                }

                var description = string.Join(" ", new[] { Get("Naam tegenpartij"), Get("Omschrijving-1"),
                    Get("Omschrijving-2"), Get("Omschrijving-3") }.Where(s => s.Length > 0));
                var counterparty = Get("Tegenrekening IBAN/BBAN");
                yield return new BankEntryModel
                {
                    Line = line,
                    AccountNumber = Get("IBAN/BBAN"),
                    Reference = Get("Volgnr"),
                    Date = date.Value,
                    Amount = value,
                    Description = description.Length == 0 ? "-" : description,
                    CounterpartyAccount = counterparty.Length == 0 ? null : counterparty
                };
            }
        }

        private static string[]? ReadFields(TextFieldParser csv)
        {
            try
            {
                return csv.ReadFields();
            }
            catch (MalformedLineException ex)
            {
                throw new InvalidDataException($"Malformed CSV at line {ex.LineNumber}.", ex);
            }
        }
    }
}
