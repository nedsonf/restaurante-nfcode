using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauranteNFcode.Migrations
{
    /// <inheritdoc />
    public partial class AddConfiguracaoReservaEMesa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumeroMesa",
                table: "Reservas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConfiguracoesReserva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFim = table.Column<TimeOnly>(type: "time", nullable: false),
                    IntervaloMinutos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracoesReserva", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ConfiguracoesReserva",
                columns: new[] { "Id", "HoraFim", "HoraInicio", "IntervaloMinutos" },
                values: new object[] { 1, new TimeOnly(22, 0, 0), new TimeOnly(19, 0, 0), 30 });

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_NumeroMesa_DataHoraReserva",
                table: "Reservas",
                columns: new[] { "NumeroMesa", "DataHoraReserva" },
                unique: true,
                filter: "[NumeroMesa] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracoesReserva");

            migrationBuilder.DropIndex(
                name: "IX_Reservas_NumeroMesa_DataHoraReserva",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "NumeroMesa",
                table: "Reservas");
        }
    }
}
