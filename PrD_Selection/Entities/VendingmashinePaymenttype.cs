using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class VendingmashinePaymenttype
{
    public int Id { get; set; }

    [JsonIgnore]public int? VendingMashineId { get; set; }

    [JsonIgnore]public int? PaymentId { get; set; }

    public virtual PaymentType? Payment { get; set; }

    public virtual VendingMachine? VendingMashine { get; set; }
}
