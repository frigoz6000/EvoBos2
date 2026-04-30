using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class StockMovement
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public string ItemId { get; set; } = null!;

    public int PeriodType { get; set; }

    public int PeriodId { get; set; }

    public int PeriodYear { get; set; }

    public decimal? OpeningQty { get; set; }

    public decimal? OpeningCost { get; set; }

    public decimal? OpeningRetail { get; set; }

    public decimal? PosSalesQty { get; set; }

    public decimal? PosSalesCost { get; set; }

    public decimal? PosSalesRetail { get; set; }

    public decimal? PosReturnsQty { get; set; }

    public decimal? PosReturnsCost { get; set; }

    public decimal? PosReturnsRetail { get; set; }

    public decimal? SupplierDeliveryQty { get; set; }

    public decimal? SupplierDeliveryCost { get; set; }

    public decimal? SupplierDeliveryRetail { get; set; }

    public decimal? SupplierReturnQty { get; set; }

    public decimal? SupplierReturnCost { get; set; }

    public decimal? SupplierReturnRetail { get; set; }

    public decimal? WasteQty { get; set; }

    public decimal? WasteCost { get; set; }

    public decimal? WasteRetail { get; set; }

    public decimal? AdjustInQty { get; set; }

    public decimal? AdjustInCost { get; set; }

    public decimal? AdjustInRetail { get; set; }

    public decimal? AdjustOutQty { get; set; }

    public decimal? AdjustOutCost { get; set; }

    public decimal? AdjustOutRetail { get; set; }

    public decimal? StockCheckQty { get; set; }

    public decimal? StockCheckCost { get; set; }

    public decimal? StockCheckRetail { get; set; }

    public decimal? ClosingQty { get; set; }

    public decimal? ClosingCost { get; set; }

    public decimal? ClosingRetail { get; set; }
}
