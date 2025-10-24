using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class RentalContract
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int EquipmentId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal Cost { get; set; }

    public decimal Deposit { get; set; }

    public string Status { get; set; } = null!;

    public virtual Client Client { get; set; } = null!;

    public virtual ICollection<Damage> Damages { get; set; } = new List<Damage>();

    public virtual Equipment Equipment { get; set; } = null!;
}
