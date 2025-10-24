using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class Equipment
{
    public int Id { get; set; }

    public int TypeId { get; set; }

    public string Brand { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int Year { get; set; }

    public string? Characteristics { get; set; }

    public decimal DailyRentalCost { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual ICollection<RentalContract> RentalContracts { get; set; } = new List<RentalContract>();

    public virtual EquipmentType Type { get; set; } = null!;
}
