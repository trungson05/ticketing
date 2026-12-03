using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Week4.Data;

[Table("ticket_types")]
public class TicketType
{
    public Guid Id { get; set; }
    public long EventId { get; set; }
    public required string Name { get; set; }
    [Precision(14, 0)]
    public decimal Price { get; set; }
    public int Total { get; set; }
    public int Sold { get; set; }
    public DateTime SaleStart { get; set; }
    public DateTime SaleEnd { get; set; }
}

[Table("orders")]
public class Order
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public long EventId { get; set; }
    public Guid TicketTypeId { get; set; }
    public int Qty { get; set; }
    [Precision(14, 0)]
    public decimal UnitPrice { get; set; }
    public required string Status { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

[Table("payments")]
public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public required string Status { get; set; }
    [Precision(18, 0)]
    public decimal Amount { get; set; }
    public DateTime Ts { get; set; }
}

[Table("tickets")]
public class Ticket
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public int Position { get; set; }
    public required string Code { get; set; }
}
