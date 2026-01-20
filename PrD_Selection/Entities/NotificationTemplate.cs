using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class NotificationTemplate
{
    public int Id { get; set; }

    public string? NotificationTemplate1 { get; set; }

    [JsonIgnore] public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
