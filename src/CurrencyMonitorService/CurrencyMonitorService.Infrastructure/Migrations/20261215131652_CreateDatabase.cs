using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CurrencyMonitorService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261215131652_CreateDatabase : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "cur");

        migrationBuilder.EnsureSchema(
            name: "dep");

        migrationBuilder.CreateTable(
            name: "currency",
            schema: "cur",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                currency_name = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_currency", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "department",
            schema: "dep",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                department_code = table.Column<int>(type: "integer", nullable: false),
                cash_code = table.Column<int>(type: "integer", nullable: false),
                department_name = table.Column<string>(type: "text", nullable: true),
                department_address = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_department", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "request",
            schema: "cur",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                request_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_request", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "non_standart_availability",
            schema: "dep",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                department_id = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "text", nullable: true),
                from_date = table.Column<DateOnly>(type: "date", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_non_standart_availability", x => x.id);
                table.ForeignKey(
                    name: "FK_non_standart_availability_department_department_id",
                    column: x => x.department_id,
                    principalSchema: "dep",
                    principalTable: "department",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "standart_availability",
            schema: "dep",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                department_id = table.Column<int>(type: "integer", nullable: false),
                day_code = table.Column<int>(type: "integer", nullable: false),
                opening_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                closing_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_standart_availability", x => x.id);
                table.ForeignKey(
                    name: "FK_standart_availability_department_department_id",
                    column: x => x.department_id,
                    principalSchema: "dep",
                    principalTable: "department",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "currency_history",
            schema: "cur",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                department_id = table.Column<int>(type: "integer", nullable: false),
                currency_id = table.Column<int>(type: "integer", nullable: false),
                request_id = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_currency_history", x => x.id);
                table.ForeignKey(
                    name: "FK_currency_history_currency_currency_id",
                    column: x => x.currency_id,
                    principalSchema: "cur",
                    principalTable: "currency",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_currency_history_department_department_id",
                    column: x => x.department_id,
                    principalSchema: "dep",
                    principalTable: "department",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_currency_history_request_request_id",
                    column: x => x.request_id,
                    principalSchema: "cur",
                    principalTable: "request",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "non_standart_availability_day",
            schema: "dep",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                nonstandart_availability_id = table.Column<long>(type: "bigint", nullable: false),
                day_code = table.Column<int>(type: "integer", maxLength: 2, nullable: false),
                opening_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                closing_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_non_standart_availability_day", x => x.id);
                table.ForeignKey(
                    name: "FK_non_standart_availability_day_non_standart_availability_non~",
                    column: x => x.nonstandart_availability_id,
                    principalSchema: "dep",
                    principalTable: "non_standart_availability",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_currency_history_currency_id",
            schema: "cur",
            table: "currency_history",
            column: "currency_id");

        migrationBuilder.CreateIndex(
            name: "IX_currency_history_department_id",
            schema: "cur",
            table: "currency_history",
            column: "department_id");

        migrationBuilder.CreateIndex(
            name: "IX_currency_history_request_id",
            schema: "cur",
            table: "currency_history",
            column: "request_id");

        migrationBuilder.CreateIndex(
            name: "IX_non_standart_availability_department_id",
            schema: "dep",
            table: "non_standart_availability",
            column: "department_id");

        migrationBuilder.CreateIndex(
            name: "IX_non_standart_availability_day_nonstandart_availability_id",
            schema: "dep",
            table: "non_standart_availability_day",
            column: "nonstandart_availability_id");

        migrationBuilder.CreateIndex(
            name: "IX_standart_availability_department_id",
            schema: "dep",
            table: "standart_availability",
            column: "department_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "currency_history",
            schema: "cur");

        migrationBuilder.DropTable(
            name: "non_standart_availability_day",
            schema: "dep");

        migrationBuilder.DropTable(
            name: "standart_availability",
            schema: "dep");

        migrationBuilder.DropTable(
            name: "currency",
            schema: "cur");

        migrationBuilder.DropTable(
            name: "request",
            schema: "cur");

        migrationBuilder.DropTable(
            name: "non_standart_availability",
            schema: "dep");

        migrationBuilder.DropTable(
            name: "department",
            schema: "dep");
    }
}
