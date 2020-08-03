using System;

namespace MoneyBackend.Services.Models.Labels
{
    public class LabelModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = "Unknown label";
    }
}
