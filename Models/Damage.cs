using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class Damage
{
    public int Id { get; set; }

    public int ContractId { get; set; }

    public string Description { get; set; } = null!;

    public decimal DamageCost { get; set; }

    public string CompensationStatus { get; set; } = null!;

    public virtual RentalContract Contract { get; set; } = null!;
}
