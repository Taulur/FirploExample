using System;
using System.Collections.Generic;

namespace Beauty_Salon.Models;

public partial class Picture
{
    public int Id { get; set; }

    public string? Picture1 { get; set; }

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
