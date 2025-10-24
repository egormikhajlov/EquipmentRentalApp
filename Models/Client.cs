using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class Client
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Contacts { get; set; }

    public string? Details { get; set; }

    public virtual ICollection<RentalContract> RentalContracts { get; set; } = new List<RentalContract>();
}
