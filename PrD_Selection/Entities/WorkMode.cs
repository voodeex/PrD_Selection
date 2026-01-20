using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class WorkMode
{
    public int Id { get; set; }

    public string? WorkMode1 { get; set; }

    [JsonIgnore]public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
