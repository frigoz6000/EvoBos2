using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class SalesTransactionPayment
{
    public int? TransactionId { get; set; }

    public string CompanyId { get; set; } = null!;

    public string StoreId { get; set; } = null!;

    public DateOnly BusinessDay { get; set; }

    public string WorkStationId { get; set; } = null!;

    public int SequenceNumber { get; set; }

    public int TransactionLineNumber { get; set; }

    public decimal? PaymentAmount { get; set; }

    public string? TenderId { get; set; }

    public string? TenderDescription { get; set; }

    public virtual SalesTransaction? Transaction { get; set; }
}
