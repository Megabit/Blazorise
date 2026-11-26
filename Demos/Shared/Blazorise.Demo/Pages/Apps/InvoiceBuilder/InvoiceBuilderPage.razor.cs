#region Using directives
using System;
using System.Collections.Generic;
#endregion

namespace Blazorise.Demo.Pages.Apps.InvoiceBuilder;

public partial class InvoiceBuilderPage
{
    public class InvoiceDraft
    {
        public string DocumentType { get; set; } = "Invoice";

        public string Number { get; set; } = "0001";

        public DateOnly IssueDate { get; set; } = DateOnly.FromDateTime( DateTime.Today );

        public DateOnly DueDate { get; set; } = DateOnly.FromDateTime( DateTime.Today.AddDays( 30 ) );

        public string PurchaseOrderNumber { get; set; }

        public string PaymentTerms { get; set; }

        public string Currency { get; set; } = "USD";

        public string Logo { get; set; }

        public InvoiceParty Sender { get; set; } = new();

        public InvoiceParty Recipient { get; set; } = new();

        public string Description { get; set; }

        public string Terms { get; set; }

        public decimal AmountPaid { get; set; }

        public string PaymentDetails { get; set; }

        public List<InvoiceItem> Items { get; set; } = [new()];

        public List<CustomField> CustomFields { get; set; } = [];
    }

    public class InvoiceItem
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal? Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public decimal TaxRate { get; set; }

        public decimal Subtotal => decimal.Round( ( Quantity ?? 0 ) * ( UnitPrice ?? 0 ), 2 );
    }

    public class CustomField
    {
        public string Name { get; set; }

        public string Text { get; set; }
    }
}