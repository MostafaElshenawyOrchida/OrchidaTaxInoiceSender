using System;
using System.Collections.Generic;
using System.Text;

namespace OrchidaTaxInoiceSender.Dtos
{
    public class InvoiceDocument
    {
        public string docInternalID { get; set; }
        public string docType { get; set; }
        public string docSubtype { get; set; }
        public string PurchaseOrderReference { get; set; }
        public string docCurrency { get; set; }
        public decimal docExchangeRate { get; set; }
        public string docDateTimeIssued { get; set; }
        public decimal extraDiscountAmount { get; set; }
        public decimal docTotal { get; set; }

        // Buyer (flat by design – matches API)
        public string buyerInternalCode { get; set; }
        public string buyerName { get; set; }
        public string buyerTaxID { get; set; }
        public string buyerCountry { get; set; }
        public string buyerCity { get; set; }
        public string buyerStreet { get; set; }

        public List<InvoiceLine> lines { get; set; } = new();
    }

}
