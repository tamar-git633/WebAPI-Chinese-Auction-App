using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialsCreate23 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BasketItem_Presents_PresentId",
                table: "BasketItem");

            migrationBuilder.RenameColumn(
                name: "presentId",
                table: "Purchases",
                newName: "PresentId");

            migrationBuilder.AlterColumn<int>(
                name: "PresentId",
                table: "BasketItem",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_PersonId",
                table: "Purchases",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_PresentId",
                table: "Purchases",
                column: "PresentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BasketItem_Presents_PresentId",
                table: "BasketItem",
                column: "PresentId",
                principalTable: "Presents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_People_PersonId",
                table: "Purchases",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Presents_PresentId",
                table: "Purchases",
                column: "PresentId",
                principalTable: "Presents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BasketItem_Presents_PresentId",
                table: "BasketItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_People_PersonId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Presents_PresentId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_PersonId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_PresentId",
                table: "Purchases");

            migrationBuilder.RenameColumn(
                name: "PresentId",
                table: "Purchases",
                newName: "presentId");

            migrationBuilder.AlterColumn<int>(
                name: "PresentId",
                table: "BasketItem",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_BasketItem_Presents_PresentId",
                table: "BasketItem",
                column: "PresentId",
                principalTable: "Presents",
                principalColumn: "Id");
        }
    }
}
