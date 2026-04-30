using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class SalesTransactionLine
{
    public string CompanyId { get; set; } = null!;

    public string StoreId { get; set; } = null!;

    public DateOnly BusinessDay { get; set; }

    public string WorkStationId { get; set; } = null!;

    public int SequenceNumber { get; set; }

    public int TransactionLineNumber { get; set; }

    public int? TransactionId { get; set; }

    public string? ItemId { get; set; }

    public string? TaxCode { get; set; }

    public string? Barcode { get; set; }

    public string? ItemDescription { get; set; }

    public bool? SellByWeight { get; set; }

    public string? DepartmentId { get; set; }

    public string? ApacsCode { get; set; }

    public decimal? RetailPrice { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? QuantitySold { get; set; }

    public decimal? SaleTaxAmount { get; set; }

    public decimal? SaleExTaxAmount { get; set; }

    public decimal? SaleIncTaxAmount { get; set; }

    public virtual SalesTransaction? Transaction { get; set; }
}
