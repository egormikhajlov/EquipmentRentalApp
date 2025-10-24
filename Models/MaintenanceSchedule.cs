using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class MaintenanceSchedule
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }

    public DateOnly? LastMaintenanceDate { get; set; }

    public DateOnly? NextMaintenanceDate { get; set; }

    public string? WorkDescription { get; set; }

    public virtual Equipment Equipment { get; set; } = null!;
}
