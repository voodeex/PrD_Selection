using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class User
{
    public int Id { get; set; }

    public string? Email { get; set; }

    public string? FullName { get; set; }

    public string? Ismanager { get; set; }

    public string? IsEngineer { get; set; }

    public double? Phone { get; set; }

    [JsonIgnore] public string? Id2 { get; set; }

    public string? IsOperator { get; set; }

    [JsonIgnore]  public int? Roleid { get; set; }

    [JsonIgnore]  public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();

    public virtual Role? Role { get; set; }

    [JsonIgnore]  public virtual ICollection<VendingMachine> VendingMachineEngineers { get; set; } = new List<VendingMachine>();

    [JsonIgnore]  public virtual ICollection<VendingMachine> VendingMachineManagers { get; set; } = new List<VendingMachine>();

    [JsonIgnore]  public virtual ICollection<VendingMachine> VendingMachineTechnicians { get; set; } = new List<VendingMachine>();

    [JsonIgnore] public virtual ICollection<VendingMachine> VendingMachineUsers { get; set; } = new List<VendingMachine>();
}
