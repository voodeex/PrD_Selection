using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class PaymentType
{
    public int Id { get; set; }

    public string? PaymentType1 { get; set; }

    [JsonIgnore] public virtual ICollection<VendingmashinePaymenttype> VendingmashinePaymenttypes { get; set; } = new List<VendingmashinePaymenttype>();
}
