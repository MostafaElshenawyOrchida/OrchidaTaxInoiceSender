using System;
using System.Collections.Generic;
using System.Text;

namespace OrchidaTaxInoiceSender.Dtos
{
    public class InvoiceLine
    {
        public string itemInternalCode { get; set; }
        public string itemDescription { get; set; }
        public decimal lineUnitValue { get; set; }
        public decimal lineQuantity { get; set; }
        public decimal lineDiscountAmount { get; set; }
        public string itemTaxCode { get; set; }
        public string lineVATRate { get; set; }
        public decimal lineT2Rate { get; set; }
    }
}
