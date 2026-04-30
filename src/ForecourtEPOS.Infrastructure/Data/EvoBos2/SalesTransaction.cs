using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class SalesTransaction
{
    public int TransactionId { get; set; }

    public string? CompanyId { get; set; }

    public string? StoreId { get; set; }

    public DateOnly? BusinessDay { get; set; }

    public string? WorkStationId { get; set; }

    public int? SequenceNumber { get; set; }

    public int? PeriodId { get; set; }

    public virtual TimePeriod? Period { get; set; }

    public virtual ICollection<SalesTransactionLine> SalesTransactionLines { get; set; } = new List<SalesTransactionLine>();

    public virtual ICollection<SalesTransactionPayment> SalesTransactionPayments { get; set; } = new List<SalesTransactionPayment>();
}
