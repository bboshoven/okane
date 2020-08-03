using Microsoft.EntityFrameworkCore.Migrations;

namespace MoneyBackend.Persistence.Migrations
{
    public partial class AddedPoolScaling : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InitialAmount",
                table: "Pool",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScaleType",
                table: "Pool",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SplitQuantity",
                table: "Pool",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SplitType",
                table: "Pool",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InitialAmount",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "ScaleType",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "SplitQuantity",
                table: "Pool");

            migrationBuilder.DropColumn(
                name: "SplitType",
                table: "Pool");
        }
    }
}
