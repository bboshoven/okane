using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NodaTime;

#nullable disable

namespace MoneyBackend.Persistence.Migrations
{
    public partial class UpdatePeriod : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pool_RecurringPool_RecurringPoolId",
                table: "Pool");

            migrationBuilder.DropTable(
                name: "RecurringPoolLabel");

            migrationBuilder.DropTable(
                name: "RecurringPool");

            migrationBuilder.DropIndex(
                name: "IX_Pool_RecurringPoolId",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "RecurringPoolId",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "SplitFactorQuantity",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "SplitQuantity",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "SplitType",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "Until",
                table: "Pool");

            migrationBuilder.AlterColumn<LocalDate>(
                name: "At",
                table: "Transaction",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<LocalDate>(
                name: "ClosedAt",
                table: "Pool",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AddColumn<Period>(
                name: "Period",
                table: "Pool",
                type: "interval",
                nullable: true);

            migrationBuilder.AddColumn<LocalDate>(
                name: "StartsAt",
                table: "Pool",
                type: "date",
                nullable: false,
                defaultValue: new NodaTime.LocalDate(1, 1, 1));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Period",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "StartsAt",
                table: "Pool");

            migrationBuilder.AlterColumn<DateTime>(
                name: "At",
                table: "Transaction",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(LocalDate),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ClosedAt",
                table: "Pool",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(LocalDate),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecurringPoolId",
                table: "Pool",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SplitFactorQuantity",
                table: "Pool",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SplitQuantity",
                table: "Pool",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SplitType",
                table: "Pool",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Until",
                table: "Pool",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "RecurringPool",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EnvironmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    RecurrenceQuantity = table.Column<int>(type: "integer", nullable: false),
                    RecurrenceType = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringPool", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecurringPool_Environment_EnvironmentId",
                        column: x => x.EnvironmentId,
                        principalTable: "Environment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecurringPoolLabel",
                columns: table => new
                {
                    LabelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecurringPoolId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringPoolLabel", x => new { x.LabelId, x.RecurringPoolId });
                    table.ForeignKey(
                        name: "FK_RecurringPoolLabel_Label_LabelId",
                        column: x => x.LabelId,
                        principalTable: "Label",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecurringPoolLabel_RecurringPool_RecurringPoolId",
                        column: x => x.RecurringPoolId,
                        principalTable: "RecurringPool",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pool_RecurringPoolId",
                table: "Pool",
                column: "RecurringPoolId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringPool_EnvironmentId",
                table: "RecurringPool",
                column: "EnvironmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringPoolLabel_RecurringPoolId",
                table: "RecurringPoolLabel",
                column: "RecurringPoolId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pool_RecurringPool_RecurringPoolId",
                table: "Pool",
                column: "RecurringPoolId",
                principalTable: "RecurringPool",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
