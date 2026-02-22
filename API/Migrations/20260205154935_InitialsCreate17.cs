using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialsCreate17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Presents_Baskets_BasketId",
                table: "Presents");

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

            migrationBuilder.DropIndex(
                name: "IX_Presents_BasketId",
                table: "Presents");

            migrationBuilder.DropColumn(
                name: "BasketId",
                table: "Presents");

            migrationBuilder.DropColumn(
                name: "Qhantity",
                table: "Baskets");

            migrationBuilder.RenameColumn(
                name: "PresentId",
                table: "Purchases",
                newName: "presentId");

            migrationBuilder.AlterColumn<int>(
                name: "PersonId",
                table: "Purchases",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "BasketItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PresentId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    BasketId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BasketItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BasketItem_Baskets_BasketId",
                        column: x => x.BasketId,
                        principalTable: "Baskets",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BasketItem_BasketId",
                table: "BasketItem",
                column: "BasketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BasketItem");

            migrationBuilder.RenameColumn(
                name: "presentId",
                table: "Purchases",
                newName: "PresentId");

            migrationBuilder.AlterColumn<int>(
                name: "PersonId",
                table: "Purchases",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "BasketId",
                table: "Presents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Qhantity",
                table: "Baskets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_PersonId",
                table: "Purchases",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_PresentId",
                table: "Purchases",
                column: "PresentId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_People_PersonId",
                table: "Purchases",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Presents_PresentId",
                table: "Purchases",
                column: "PresentId",
                principalTable: "Presents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
