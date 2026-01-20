using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class Maintenance
{
    public int Id { get; set; }

    public string? Date { get; set; }

    public string? IssuesFound { get; set; }

    [JsonIgnore]  public int? VendingMachineId { get; set; }

    [JsonIgnore]  public int? FullNameId { get; set; }

    public string? WorkDescription { get; set; }

    public int? ColumnName { get; set; }

    public virtual User? FullName { get; set; }

    public virtual VendingMachine? VendingMachine { get; set; }
}
