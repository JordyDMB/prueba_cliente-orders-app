using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClienteOrders.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var createdAt = new DateTime(2026, 5, 20, 0, 0, 0, DateTimeKind.Utc);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "FullName", "CreatedAt", "UpdatedAt" },
                values: new object[,]
                {
                    {
                        new Guid("11111111-1111-1111-1111-111111111111"),
                        "admin@clienteorders.dev",
                        "$2a$11$AhgmG53SV5zrpp8W3Z1PLOFtlh8W/dLxB8Us/1R3spf3064lXZbxW",
                        "Administrador Demo",
                        createdAt,
                        createdAt
                    }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[]
                {
                    "Id",
                    "FirstName",
                    "LastName",
                    "Email",
                    "Phone",
                    "DocumentNumber",
                    "Address",
                    "IsActive",
                    "CreatedAt",
                    "UpdatedAt"
                },
                values: new object[,]
                {
                    {
                        new Guid("22222222-2222-2222-2222-222222222221"),
                        "Maria",
                        "Perez",
                        "maria.perez@example.com",
                        "0991111111",
                        "0912345678",
                        "Av. Amazonas N34-120, Quito",
                        true,
                        createdAt,
                        createdAt
                    },
                    {
                        new Guid("22222222-2222-2222-2222-222222222222"),
                        "Juan",
                        "Andrade",
                        "juan.andrade@example.com",
                        "0992222222",
                        "1712345678",
                        "Cdla. Kennedy Norte, Guayaquil",
                        true,
                        createdAt,
                        createdAt
                    },
                    {
                        new Guid("22222222-2222-2222-2222-222222222223"),
                        "Carla",
                        "Vera",
                        "carla.vera@example.com",
                        "0993333333",
                        "0998765432",
                        "Av. 12 de Abril, Cuenca",
                        true,
                        createdAt,
                        createdAt
                    },
                    {
                        new Guid("22222222-2222-2222-2222-222222222224"),
                        "Cliente",
                        "Inactivo",
                        "cliente.inactivo@example.com",
                        "0994444444",
                        "0999999999",
                        "Direccion de referencia",
                        false,
                        createdAt,
                        createdAt
                    }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[]
                {
                    "Id",
                    "OrderNumber",
                    "CustomerId",
                    "Status",
                    "OrderDate",
                    "TotalAmount",
                    "Notes",
                    "CompletedAt",
                    "CancelledAt",
                    "CreatedAt",
                    "UpdatedAt"
                },
                values: new object[,]
                {
                    {
                        new Guid("33333333-3333-3333-3333-333333333331"),
                        "ORD-2026-00001",
                        new Guid("22222222-2222-2222-2222-222222222221"),
                        0,
                        new DateTime(2026, 5, 18, 10, 0, 0, DateTimeKind.Utc),
                        85.50m,
                        "Pedido pendiente de prueba",
                        null,
                        null,
                        createdAt,
                        createdAt
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333332"),
                        "ORD-2026-00002",
                        new Guid("22222222-2222-2222-2222-222222222222"),
                        1,
                        new DateTime(2026, 5, 19, 11, 0, 0, DateTimeKind.Utc),
                        140.00m,
                        "Pedido completado de prueba",
                        new DateTime(2026, 5, 19, 15, 0, 0, DateTimeKind.Utc),
                        null,
                        createdAt,
                        createdAt
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333333"),
                        "ORD-2026-00003",
                        new Guid("22222222-2222-2222-2222-222222222223"),
                        2,
                        new DateTime(2026, 5, 20, 9, 0, 0, DateTimeKind.Utc),
                        75.00m,
                        "Pedido cancelado de prueba",
                        null,
                        new DateTime(2026, 5, 20, 10, 30, 0, DateTimeKind.Utc),
                        createdAt,
                        createdAt
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333334"),
                        "ORD-2026-00004",
                        new Guid("22222222-2222-2222-2222-222222222221"),
                        0,
                        new DateTime(2026, 4, 30, 14, 0, 0, DateTimeKind.Utc),
                        200.00m,
                        "Pedido pendiente historico",
                        null,
                        null,
                        createdAt,
                        createdAt
                    }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "OrderId", "ProductName", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    {
                        new Guid("44444444-4444-4444-4444-444444444441"),
                        new Guid("33333333-3333-3333-3333-333333333331"),
                        "Teclado mecanico",
                        2,
                        25.50m
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444442"),
                        new Guid("33333333-3333-3333-3333-333333333331"),
                        "Mouse inalambrico",
                        1,
                        34.50m
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444443"),
                        new Guid("33333333-3333-3333-3333-333333333332"),
                        "Monitor 24 pulgadas",
                        1,
                        120.00m
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444444"),
                        new Guid("33333333-3333-3333-3333-333333333332"),
                        "Cable HDMI",
                        2,
                        10.00m
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444445"),
                        new Guid("33333333-3333-3333-3333-333333333333"),
                        "Audifonos",
                        1,
                        75.00m
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444446"),
                        new Guid("33333333-3333-3333-3333-333333333334"),
                        "Silla ergonomica",
                        1,
                        200.00m
                    }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("44444444-4444-4444-4444-444444444441"),
                    new Guid("44444444-4444-4444-4444-444444444442"),
                    new Guid("44444444-4444-4444-4444-444444444443"),
                    new Guid("44444444-4444-4444-4444-444444444444"),
                    new Guid("44444444-4444-4444-4444-444444444445"),
                    new Guid("44444444-4444-4444-4444-444444444446")
                });

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("33333333-3333-3333-3333-333333333331"),
                    new Guid("33333333-3333-3333-3333-333333333332"),
                    new Guid("33333333-3333-3333-3333-333333333333"),
                    new Guid("33333333-3333-3333-3333-333333333334")
                });

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("22222222-2222-2222-2222-222222222221"),
                    new Guid("22222222-2222-2222-2222-222222222222"),
                    new Guid("22222222-2222-2222-2222-222222222223"),
                    new Guid("22222222-2222-2222-2222-222222222224")
                });

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));
        }
    }
}
