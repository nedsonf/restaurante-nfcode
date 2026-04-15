using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauranteNFcode.Migrations
{
    /// <inheritdoc />
    public partial class AddSugestoesDoDia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SugestoesDoDia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataReferencia = table.Column<DateOnly>(type: "date", nullable: false),
                    Periodo = table.Column<int>(type: "int", nullable: false),
                    ItemCardapioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SugestoesDoDia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SugestoesDoDia_ItensCardapio_ItemCardapioId",
                        column: x => x.ItemCardapioId,
                        principalTable: "ItensCardapio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesDoDia_DataReferencia_Periodo",
                table: "SugestoesDoDia",
                columns: new[] { "DataReferencia", "Periodo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesDoDia_ItemCardapioId",
                table: "SugestoesDoDia",
                column: "ItemCardapioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SugestoesDoDia");
        }
    }
}
