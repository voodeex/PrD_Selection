using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PrD_Selection.Entities;

public partial class Role
{
    public int Id { get; set; }

    public string? Role1 { get; set; }

    [JsonIgnore] public virtual ICollection<User> Users { get; set; } = new List<User>();
}
