using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class StockSupplierItem
{
    public int Id { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? SupplierId { get; set; }

    public string? ProductCode { get; set; }

    public string? ItemId { get; set; }

    public decimal? PackCost { get; set; }

    public decimal? PackSize { get; set; }

    public decimal? UnitCost { get; set; }

    public bool? PromotionFlag { get; set; }

    public DateTime? PromStartDate { get; set; }

    public DateTime? PromEndDate { get; set; }

    public decimal? PromCost { get; set; }

    public decimal? PromPackSize { get; set; }

    public decimal? PromUnitCost { get; set; }
}
