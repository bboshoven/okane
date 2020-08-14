using System;

namespace MoneyBackend.Models.Common
{
    public class PeriodInputModel
    {
        public DateTimeOffset? From { get; set; }

        public DateTimeOffset? Until { get; set; }
    }
}
