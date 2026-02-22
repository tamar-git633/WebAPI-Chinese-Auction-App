using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialsCreate8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_People_Purchases_PurchaseId",
                table: "People");

            migrationBuilder.DropIndex(
                name: "IX_People_PurchaseId",
                table: "People");

            migrationBuilder.DropColumn(
                name: "PurchaseId",
                table: "People");

            migrationBuilder.AddColumn<int>(
                name: "PersonId",
                table: "Purchases",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseDate",
                table: "Purchases",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_PersonId",
                table: "Purchases",
                column: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_People_PersonId",
                table: "Purchases",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_People_PersonId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_PersonId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "PersonId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "PurchaseDate",
                table: "Purchases");

            migrationBuilder.AddColumn<int>(
                name: "PurchaseId",
                table: "People",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_People_PurchaseId",
                table: "People",
                column: "PurchaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_People_Purchases_PurchaseId",
                table: "People",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id");
        }
    }
}
