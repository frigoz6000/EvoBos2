using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class StockDepartment
{
    public string DepartmentId { get; set; } = null!;

    public string DepartmentDescription { get; set; } = null!;

    public int TaxSchemeId { get; set; }

    public int TaxId { get; set; }

    public string ApacsCode { get; set; } = null!;

    public bool? Fuel { get; set; }

    public bool? Value { get; set; }

    public int? RequiredMargin { get; set; }
}
