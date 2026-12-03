using Microsoft.EntityFrameworkCore;

namespace Week4.Data;

public class ShardContext(DbContextOptions<ShardContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder model)
    {
        var types = model.Entity<TicketType>();
        types.HasAlternateKey(t => new { t.EventId, t.Id });
        types.HasIndex(t => new { t.EventId, t.Name }).IsUnique();
        types.ToTable(t =>
        {
            t.HasCheckConstraint("ck_type_inventory", "event_id > 0 AND total >= 0 AND sold BETWEEN 0 AND total");
            t.HasCheckConstraint("ck_type_sale", "price >= 0 AND sale_end > sale_start");
        });

        var orders = model.Entity<Order>();
        orders.HasOne<TicketType>().WithMany()
            .HasForeignKey(o => new { o.EventId, o.TicketTypeId })
            .HasPrincipalKey(t => new { t.EventId, t.Id }).OnDelete(DeleteBehavior.Restrict);
        orders.HasIndex(o => o.BookingId).IsUnique();
        orders.HasIndex(o => new { o.UserId, o.CreatedAt, o.Id });
        orders.HasIndex(o => o.ExpiresAt).HasFilter("status = 'PENDING_PAYMENT'");
        orders.ToTable(t =>
        {
            t.HasCheckConstraint("ck_order_quantity_price", "qty > 0 AND unit_price >= 0");
            t.HasCheckConstraint("ck_order_expiry", "expires_at > created_at");
            t.HasCheckConstraint("ck_order_status",
                "status IN ('PENDING_PAYMENT', 'PAID', 'ISSUED', 'EXPIRED', 'CANCELLED', 'REJECTED')");
        });

        var payments = model.Entity<Payment>();
        payments.HasOne<Order>().WithOne().HasForeignKey<Payment>(p => p.OrderId).OnDelete(DeleteBehavior.Restrict);
        payments.ToTable(t => t.HasCheckConstraint("ck_payment_result",
            "amount >= 0 AND status IN ('SUCCEEDED', 'FAILED')"));

        var tickets = model.Entity<Ticket>();
        tickets.HasOne<Order>().WithMany().HasForeignKey(t => t.OrderId).OnDelete(DeleteBehavior.Restrict);
        tickets.HasIndex(t => t.Code).IsUnique();
        tickets.HasIndex(t => new { t.OrderId, t.Position }).IsUnique();
        tickets.ToTable(t => t.HasCheckConstraint("ck_ticket_position", "position > 0"));

        DataConfiguration.UseSnakeCaseColumns(model);
    }
}
