using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoneyBackend.Persistence.Migrations
{
    public partial class AddAccountCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Account",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Account");
        }
    }
}
