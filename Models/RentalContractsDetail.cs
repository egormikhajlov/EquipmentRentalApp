using System;
using System.Collections.Generic;

namespace EquipmentRentalApp.Models;

public partial class RentalContractsDetail
{
    public int ContractId { get; set; }

    public string ClientName { get; set; } = null!;

    public string EquipmentName { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int? RentalDays { get; set; }

    public decimal Cost { get; set; }

    public decimal Deposit { get; set; }

    public string Status { get; set; } = null!;
}
