namespace BistroCore.Api.Models;

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Cooking = 2,
    ReadyForDelivery = 3,
    Delivering = 4,
    Delivered = 5,
    Cancelled = 6
}
