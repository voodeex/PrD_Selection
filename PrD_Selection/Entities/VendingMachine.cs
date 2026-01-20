using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class VendingMachine
{
    public int Id { get; set; }

    public int? SerialNumber { get; set; }

    public string? Name { get; set; }

    [JsonIgnore] public int? UserId { get; set; }

    public string? RfidCashCollection { get; set; }

    public string? Notes { get; set; }

    public string? Location { get; set; }

    [JsonIgnore]public int? WorkModeid { get; set; }

    public string? RfidLoading { get; set; }

    [JsonIgnore]public int? Modelid { get; set; }

    public string? KitOnlineId { get; set; }

    [JsonIgnore]public int? Companyid { get; set; }

    [JsonIgnore]public int? CriticalThresholdTemplateid { get; set; }

    [JsonIgnore]public int? ServicePriorityid { get; set; }

    [JsonIgnore]public int? Managerid { get; set; }

    [JsonIgnore]public int? Statusid { get; set; }

    [JsonIgnore]public int? NotificationTemplateid { get; set; }

    public string? WorkingHours { get; set; }

    [JsonIgnore]public int? Engineerid { get; set; }

    public string? InstallDate { get; set; }

    [JsonIgnore]public int? Placeid { get; set; }

    [JsonIgnore]public int? Operatorid { get; set; }

    [JsonIgnore]public int? Technicianid { get; set; }

    public string? LastMaintenanceDate { get; set; }

    public string? RfidService { get; set; }

    public string? Coordinates { get; set; }

    public double? TotalIncome { get; set; }

    public string? Timezone { get; set; }

    public string? _2 { get; set; }

    public string? _3 { get; set; }

    public virtual Company? Company { get; set; }

    public virtual CriticalThresholdTemplate? CriticalThresholdTemplate { get; set; }

    public virtual User? Engineer { get; set; }

    [JsonIgnore]public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();

    public virtual User? Manager { get; set; }

    public virtual Model? Model { get; set; }

    public virtual NotificationTemplate? NotificationTemplate { get; set; }

    public virtual Operator? Operator { get; set; }

    public virtual Place? Place { get; set; }

    [JsonIgnore]public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ServicePriority? ServicePriority { get; set; }

    public virtual Status? Status { get; set; }

    public virtual User? Technician { get; set; }

    public virtual User? User { get; set; }

    [JsonIgnore]public virtual ICollection<VendingmashinePaymenttype> VendingmashinePaymenttypes { get; set; } = new List<VendingmashinePaymenttype>();

    public virtual WorkMode? WorkMode { get; set; }
}
