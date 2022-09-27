using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Services.Models.Account
{
    public class AccountModel : BaseModel
    {
        public string Name { get; set; } = "Unknown name";

        public string Number { get; set; } = "Unknown number";

        public bool Main { get; set; }

        public string? Category { get; set; }
    }
}
