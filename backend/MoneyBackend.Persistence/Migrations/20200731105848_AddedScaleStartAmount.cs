using Microsoft.EntityFrameworkCore.Migrations;

namespace MoneyBackend.Persistence.Migrations
{
    public partial class AddedScaleStartAmount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ScaleStartAmount",
                table: "Pool",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ScaleStartAmount",
                table: "Pool");
        }
    }
}
