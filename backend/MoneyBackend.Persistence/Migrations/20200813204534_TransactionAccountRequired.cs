using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MoneyBackend.Persistence.Migrations
{
    public partial class TransactionAccountRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_RecurringTransaction_RecurringTransactionId",
                table: "Transaction");

            migrationBuilder.DropTable(
                name: "RecurringTransaction");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_RecurringTransactionId",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "Recurrence",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "RecurringTransactionId",
                table: "Transaction");

            migrationBuilder.AlterColumn<Guid>(
                name: "AccountId",
                table: "Transaction",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Main",
                table: "Account",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Main",
                table: "Account");

            migrationBuilder.AlterColumn<Guid>(
                name: "AccountId",
                table: "Transaction",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<int>(
                name: "Recurrence",
                table: "Transaction",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecurringTransactionId",
                table: "Transaction",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RecurringTransaction",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    At = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ChangedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    EnvironmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecurrenceNumberOfTimes = table.Column<int>(type: "integer", nullable: true),
                    RecurrenceQuantity = table.Column<int>(type: "integer", nullable: false),
                    RecurrenceType = table.Column<int>(type: "integer", nullable: false),
                    RecurrenceUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecurringTransaction_Environment_EnvironmentId",
                        column: x => x.EnvironmentId,
                        principalTable: "Environment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_RecurringTransactionId",
                table: "Transaction",
                column: "RecurringTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringTransaction_EnvironmentId",
                table: "RecurringTransaction",
                column: "EnvironmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_RecurringTransaction_RecurringTransactionId",
                table: "Transaction",
                column: "RecurringTransactionId",
                principalTable: "RecurringTransaction",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
