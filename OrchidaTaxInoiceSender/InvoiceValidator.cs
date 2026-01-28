using OrchidaTaxInoiceSender.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrchidaTaxInoiceSender
{
    public static class InvoiceValidator
    {
        public static List<string> Validate(InvoiceDocument doc)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(doc.docInternalID))
                errors.Add("Invoice Internal ID is required");

            if (string.IsNullOrWhiteSpace(doc.buyerTaxID))
                errors.Add("Buyer Tax ID is required");

            if (!doc.lines.Any())
                errors.Add("Invoice must contain at least one line");

            foreach (var line in doc.lines)
            {
                if (line.lineQuantity <= 0)
                    errors.Add($"Invalid quantity for item {line.itemInternalCode}");
            }

            return errors;
        }
    }
}
