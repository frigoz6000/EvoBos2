using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class SalesByItem
{
    public int DateId { get; set; }

    public int PeriodId { get; set; }

    public int? CompanyId { get; set; }

    public int? StoreId { get; set; }

    public string ItemId { get; set; } = null!;

    public int TaxSchemeId { get; set; }

    public int TaxId { get; set; }

    public decimal? SaleQuantity { get; set; }

    public decimal? SaleTaxAmount { get; set; }

    public decimal? SaleExTaxAmount { get; set; }

    public decimal? SaleIncTaxAmount { get; set; }

    public decimal? SaleCost { get; set; }

    public decimal? MarkedDownQuantity { get; set; }

    public decimal? MarkedDownValue { get; set; }

    public decimal? PromotionCount { get; set; }

    public decimal? PromotionValue { get; set; }
}
