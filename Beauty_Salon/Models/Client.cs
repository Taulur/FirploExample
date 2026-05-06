using System;
using System.Collections.Generic;

namespace Beauty_Salon.Models;

public partial class Client
{
    public int Id { get; set; }

    public string? SecondName { get; set; }

    public string? FirstName { get; set; }

    public string? ThirdName { get; set; }

    public string? Floor { get; set; }

    public string? Number { get; set; }

    public DateTime? Birthday { get; set; }

    public string? Email { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<ServiceClient> ServiceClients { get; set; } = new List<ServiceClient>();
}
