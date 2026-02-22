using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialsCreate3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_People_WinnerId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_WinnerId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "WinnerId",
                table: "Purchases");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WinnerId",
                table: "Purchases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_WinnerId",
                table: "Purchases",
                column: "WinnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_People_WinnerId",
                table: "Purchases",
                column: "WinnerId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
