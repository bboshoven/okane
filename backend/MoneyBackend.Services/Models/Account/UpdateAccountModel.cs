using System;

namespace MoneyBackend.Services.Models.Account
{
    public class UpdateAccountModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = "Unknown name";

        public string Number { get; set; } = "Unknown number";

        public bool Main { get; set; }

        public string? Category { get; set; }
    }
}
