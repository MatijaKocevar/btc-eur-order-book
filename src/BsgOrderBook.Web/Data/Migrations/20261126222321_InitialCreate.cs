using System;

using Microsoft.EntityFrameworkCore.Migrations;

using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BsgOrderBook.Web.Data.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrderBookSnapshots",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                AcquiredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExchangeTimestamp = table.Column<long>(type: "bigint", nullable: false),
                PayloadJson = table.Column<string>(type: "text", nullable: false),
                BidCount = table.Column<int>(type: "integer", nullable: false),
                AskCount = table.Column<int>(type: "integer", nullable: false),
                BestBid = table.Column<decimal>(type: "numeric", nullable: true),
                BestAsk = table.Column<decimal>(type: "numeric", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderBookSnapshots", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderBookSnapshots_AcquiredAtUtc",
            table: "OrderBookSnapshots",
            column: "AcquiredAtUtc");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderBookSnapshots");
    }
}
