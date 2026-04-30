using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class StockBarcode
{
    public int Id { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? Barcode { get; set; }

    public string? ItemId { get; set; }

    public string? BarcodeDesc { get; set; }

    public decimal? RetailPrice { get; set; }

    public decimal? Rrp { get; set; }

    public int? NetSize { get; set; }

    public string? NetUnit { get; set; }

    public int? CompSize { get; set; }

    public string? CompUnit { get; set; }

    public decimal? RetailFactor { get; set; }
}
