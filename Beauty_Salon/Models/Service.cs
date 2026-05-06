using System;
using System.Collections.Generic;

namespace Beauty_Salon.Models;

public partial class Service
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int PictureId { get; set; }
    public double? Length { get; set; }
    public double? Price { get; set; }
    public double? Discount { get; set; }
    public string? VisualDiscount
    {
        get
        {
            return Convert.ToString(Discount*100);
        }
    }

    public decimal? FinalPrice
    {
        get
        {
            decimal discount = (decimal)Discount;
            decimal price = (decimal)Price; 
            return Math.Round(price * (1 - discount));
        }
    }

    public virtual Picture Picture { get; set; } = null!;

    public virtual ICollection<ServiceClient> ServiceClients { get; set; } = new List<ServiceClient>();
}
