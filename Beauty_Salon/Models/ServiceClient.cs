using System;
using System.Collections.Generic;

namespace Beauty_Salon.Models;

public partial class ServiceClient
{
    public int Id { get; set; }

    public int ServiceId { get; set; }

    public DateTime? StartedAt { get; set; }

    public int ClientId { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
