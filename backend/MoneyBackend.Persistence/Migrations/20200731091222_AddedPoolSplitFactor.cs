using Microsoft.EntityFrameworkCore.Migrations;

namespace MoneyBackend.Persistence.Migrations
{
    public partial class AddedPoolSplitFactor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SplitFactorQuantity",
                table: "Pool",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SplitFactorQuantity",
                table: "Pool");
        }
    }
}
