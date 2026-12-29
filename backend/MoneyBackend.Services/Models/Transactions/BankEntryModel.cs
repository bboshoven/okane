using NodaTime;

namespace MoneyBackend.Services.Models.Transactions
{
    public class BankEntryModel
    {
        public long Line { get; set; }

        public string AccountNumber { get; set; } = "";

        public string Reference { get; set; } = "";

        public LocalDate Date { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; } = "";

        public string? CounterpartyAccount { get; set; }
    }
}
