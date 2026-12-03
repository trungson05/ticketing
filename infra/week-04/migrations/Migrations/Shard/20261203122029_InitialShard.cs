using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Week4.Data.Migrations.Shard
{
    /// <inheritdoc />
    public partial class InitialShard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ticket_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    price = table.Column<decimal>(type: "numeric(14,0)", precision: 14, scale: 0, nullable: false),
                    total = table.Column<int>(type: "integer", nullable: false),
                    sold = table.Column<int>(type: "integer", nullable: false),
                    sale_start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    sale_end = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_types", x => x.id);
                    table.UniqueConstraint("AK_ticket_types_event_id_id", x => new { x.event_id, x.id });
                    table.CheckConstraint("ck_type_inventory", "event_id > 0 AND total >= 0 AND sold BETWEEN 0 AND total");
                    table.CheckConstraint("ck_type_sale", "price >= 0 AND sale_end > sale_start");
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    booking_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<long>(type: "bigint", nullable: false),
                    ticket_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    qty = table.Column<int>(type: "integer", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(14,0)", precision: 14, scale: 0, nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.id);
                    table.CheckConstraint("ck_order_expiry", "expires_at > created_at");
                    table.CheckConstraint("ck_order_quantity_price", "qty > 0 AND unit_price >= 0");
                    table.CheckConstraint("ck_order_status", "status IN ('PENDING_PAYMENT', 'PAID', 'ISSUED', 'EXPIRED', 'CANCELLED', 'REJECTED')");
                    table.ForeignKey(
                        name: "FK_orders_ticket_types_event_id_ticket_type_id",
                        columns: x => new { x.event_id, x.ticket_type_id },
                        principalTable: "ticket_types",
                        principalColumns: new[] { "event_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,0)", precision: 18, scale: 0, nullable: false),
                    ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payments", x => x.id);
                    table.CheckConstraint("ck_payment_result", "amount >= 0 AND status IN ('SUCCEEDED', 'FAILED')");
                    table.ForeignKey(
                        name: "FK_payments_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tickets", x => x.id);
                    table.CheckConstraint("ck_ticket_position", "position > 0");
                    table.ForeignKey(
                        name: "FK_tickets_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_orders_booking_id",
                table: "orders",
                column: "booking_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_orders_event_id_ticket_type_id",
                table: "orders",
                columns: new[] { "event_id", "ticket_type_id" });

            migrationBuilder.CreateIndex(
                name: "IX_orders_expires_at",
                table: "orders",
                column: "expires_at",
                filter: "status = 'PENDING_PAYMENT'");

            migrationBuilder.CreateIndex(
                name: "IX_orders_user_id_created_at_id",
                table: "orders",
                columns: new[] { "user_id", "created_at", "id" });

            migrationBuilder.CreateIndex(
                name: "IX_payments_order_id",
                table: "payments",
                column: "order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_types_event_id_name",
                table: "ticket_types",
                columns: new[] { "event_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tickets_code",
                table: "tickets",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tickets_order_id_position",
                table: "tickets",
                columns: new[] { "order_id", "position" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "payments");

            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "ticket_types");
        }
    }
}
