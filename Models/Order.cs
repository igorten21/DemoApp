using System;
using System.ComponentModel.DataAnnotations;

public class Order
{
    [Key]
    public string OrderArticle { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    
    public int PickupPointId { get; set; }
    public PickupPoint PickupPoint { get; set; }
    
    public int StatusId { get; set; }
    public OrderStatus Status { get; set; }
}

public class OrderStatus
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class PickupPoint
{
    public int Id { get; set; }
    public string Address { get; set; }
}