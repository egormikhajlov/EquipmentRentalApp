using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class AvailableEquipment
{
    public int EquipmentId { get; set; }

    public string EquipmentType { get; set; } = null!;

    public string Brand { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int Year { get; set; }

    public string? Characteristics { get; set; }

    public decimal DailyRentalCost { get; set; }
}
