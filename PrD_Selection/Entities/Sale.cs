using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class Sale
{
    public int Id { get; set; }

    public string? Timestamp { get; set; }

    [JsonIgnore] public int? ProductId { get; set; }

    public string? TotalPrice { get; set; }

    public int? Quantity { get; set; }

    [JsonIgnore] public int? PaymentMethodid { get; set; }

    public virtual PaymentMethod? PaymentMethod { get; set; }

    public virtual Product? Product { get; set; }
}
