using System;
using System.Collections.Generic;

namespace MoneyBackend.Services.Exceptions
{
    public class ExceptionInformation
    {
        public string? Reference { get; set; }

        public string Message { get; set; } = "Unspecified error occured";
    }

    public class CustomException : Exception
    {
        public CustomException()
        {
        }

        public CustomException(string message, string? reference = null)
        {
            Exceptions.Add(new ExceptionInformation
            {
                Message = message,
                Reference = reference
            });
        }

        public List<ExceptionInformation> Exceptions { get; set; } = new List<ExceptionInformation>();
    }
}
