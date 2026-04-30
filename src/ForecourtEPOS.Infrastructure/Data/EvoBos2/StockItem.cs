using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class StockItem
{
    public int Id { get; set; }

    public DateTime DateCreated { get; set; }

    public string ItemId { get; set; } = null!;

    public string ItemDescription { get; set; } = null!;

    public string? ExtraDescription { get; set; }

    public int ItemStatus { get; set; }

    public int? TaxSchemeId { get; set; }

    public int? TaxId { get; set; }

    public string? DepartmentId { get; set; }

    public decimal? Retail { get; set; }

    public decimal? Rrp { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? Margin { get; set; }

    public int? MinStock { get; set; }

    public int? SalesType { get; set; }

    public int? StockType { get; set; }

    public int? ApacsCode { get; set; }

    public int? MinSellAge { get; set; }

    public int? LooksLikeAge { get; set; }

    public bool? AuthSale { get; set; }

    public bool? WeightReq { get; set; }

    public bool? AllowReturn { get; set; }

    public bool? AllowStaffDiscount { get; set; }

    public bool? AllowPromDiscount { get; set; }

    public bool? AllowNoDiscount { get; set; }

    public bool? AllowStorePricing { get; set; }
}
