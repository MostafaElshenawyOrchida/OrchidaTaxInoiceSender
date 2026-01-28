using OrchidaTaxInoiceSender.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrchidaTaxInoiceSender.Interfaces
{
    public interface IInvoiceApiClient
    {
        Task<string> SendInvoiceAsync(string jsonContent);
    }
}
