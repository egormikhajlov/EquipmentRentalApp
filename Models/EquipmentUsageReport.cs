using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class EquipmentUsageReport
{
    public int EquipmentId { get; set; }

    public string EquipmentName { get; set; } = null!;

    public string EquipmentType { get; set; } = null!;

    public int? RentalCount { get; set; }

    public int? TotalRentalDays { get; set; }
}
