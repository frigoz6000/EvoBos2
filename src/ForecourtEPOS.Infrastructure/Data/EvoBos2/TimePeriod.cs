using System;
using System.Collections.Generic;

namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public partial class TimePeriod
{
    public int PeriodId { get; set; }

    public DateOnly Date { get; set; }

    public int Day { get; set; }

    public int Week { get; set; }

    public int Month { get; set; }

    public int Quarter { get; set; }

    public int Year { get; set; }

    public virtual ICollection<SalesTransaction> SalesTransactions { get; set; } = new List<SalesTransaction>();
}
