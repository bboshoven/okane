using System;
using MoneyBackend.Constants;

namespace MoneyBackend.Services.Models.Common
{
    public class DropdownModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Label { get; set; } = "";

        public DropdownEntityType Entity { get; set; }
    }
}
