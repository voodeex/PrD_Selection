using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Price { get; set; }

    public int? MinStock { get; set; }

    [JsonIgnore] public int VendingMachineId { get; set; }

    public string? Description { get; set; }

    public int? QuantityAvailable { get; set; }

    public string? SalesTrend { get; set; }

    [JsonIgnore] public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual VendingMachine VendingMachine { get; set; } = null!;
}
