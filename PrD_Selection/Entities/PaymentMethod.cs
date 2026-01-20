using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class PaymentMethod
{
    public int Id { get; set; }

    public string? PaymentMethod1 { get; set; }

    [JsonIgnore] public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
