using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MoneyBackend.Persistence.Migrations
{
    public partial class AddedLabelsAndPoolType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EndedAt",
                table: "RecurringPool",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "RecurringPool",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PoolLabel",
                columns: table => new
                {
                    PoolId = table.Column<Guid>(nullable: false),
                    LabelId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoolLabel", x => new { x.LabelId, x.PoolId });
                    table.ForeignKey(
                        name: "FK_PoolLabel_Label_LabelId",
                        column: x => x.LabelId,
                        principalTable: "Label",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PoolLabel_Pool_PoolId",
                        column: x => x.PoolId,
                        principalTable: "Pool",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecurringPoolLabel",
                columns: table => new
                {
                    RecurringPoolId = table.Column<Guid>(nullable: false),
                    LabelId = table.Column<Guid>(nullable: false)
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
                name: "IX_PoolLabel_PoolId",
                table: "PoolLabel",
                column: "PoolId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringPoolLabel_RecurringPoolId",
                table: "RecurringPoolLabel",
                column: "RecurringPoolId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PoolLabel");

            migrationBuilder.DropTable(
                name: "RecurringPoolLabel");

            migrationBuilder.DropColumn(
                name: "EndedAt",
                table: "RecurringPool");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "RecurringPool");
        }
    }
}
