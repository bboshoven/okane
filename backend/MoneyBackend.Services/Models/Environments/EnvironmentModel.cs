using MoneyBackend.Services.Models.Common;

namespace MoneyBackend.Services.Models.Environments
{
    public class EnvironmentModel : BaseModel
    {
        public string Purpose { get; set; } = "Unknown";

        public string? Company { get; set; }
    }
}
