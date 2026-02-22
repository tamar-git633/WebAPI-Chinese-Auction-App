using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialsCreate16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Baskets_People_OwnerId",
                table: "Baskets");

            migrationBuilder.DropForeignKey(
                name: "FK_Baskets_Presents_PresentId",
                table: "Baskets");

            migrationBuilder.DropIndex(
                name: "IX_Baskets_OwnerId",
                table: "Baskets");

            migrationBuilder.DropIndex(
                name: "IX_Baskets_PresentId",
                table: "Baskets");

            migrationBuilder.DropColumn(
                name: "MyPresents",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Baskets");

            migrationBuilder.RenameColumn(
                name: "PresentId",
                table: "Baskets",
                newName: "PersonId");

            migrationBuilder.AddColumn<int>(
                name: "BasketId",
                table: "Presents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Presents_BasketId",
                table: "Presents",
                column: "BasketId");

            migrationBuilder.AddForeignKey(
                name: "FK_Presents_Baskets_BasketId",
                table: "Presents",
                column: "BasketId",
                principalTable: "Baskets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Presents_Baskets_BasketId",
                table: "Presents");

            migrationBuilder.DropIndex(
                name: "IX_Presents_BasketId",
                table: "Presents");

            migrationBuilder.DropColumn(
                name: "BasketId",
                table: "Presents");

            migrationBuilder.RenameColumn(
                name: "PersonId",
                table: "Baskets",
                newName: "PresentId");

            migrationBuilder.AddColumn<string>(
                name: "MyPresents",
                table: "Donors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Baskets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Baskets_OwnerId",
                table: "Baskets",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Baskets_PresentId",
                table: "Baskets",
                column: "PresentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Baskets_People_OwnerId",
                table: "Baskets",
                column: "OwnerId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Baskets_Presents_PresentId",
                table: "Baskets",
                column: "PresentId",
                principalTable: "Presents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
