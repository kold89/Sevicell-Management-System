using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class RepairDraft
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string DeviceName { get; set; } = null!;

    public string Imei { get; set; } = null!;

    public string Problem { get; set; } = null!;

    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
