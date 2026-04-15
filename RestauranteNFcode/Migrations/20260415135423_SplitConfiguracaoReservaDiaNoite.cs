using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauranteNFcode.Migrations
{
    /// <inheritdoc />
    public partial class SplitConfiguracaoReservaDiaNoite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IntervaloMinutos",
                table: "ConfiguracoesReserva",
                newName: "IntervaloJantarMinutos");

            migrationBuilder.RenameColumn(
                name: "HoraInicio",
                table: "ConfiguracoesReserva",
                newName: "HoraInicioJantar");

            migrationBuilder.RenameColumn(
                name: "HoraFim",
                table: "ConfiguracoesReserva",
                newName: "HoraFimJantar");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HoraInicioAlmoco",
                table: "ConfiguracoesReserva",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(11, 0, 0));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HoraFimAlmoco",
                table: "ConfiguracoesReserva",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(14, 0, 0));

            migrationBuilder.AddColumn<int>(
                name: "IntervaloAlmocoMinutos",
                table: "ConfiguracoesReserva",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.UpdateData(
                table: "ConfiguracoesReserva",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "HoraFimAlmoco", "HoraInicioAlmoco", "IntervaloAlmocoMinutos" },
                values: new object[] { new TimeOnly(14, 0, 0), new TimeOnly(11, 0, 0), 30 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HoraFimAlmoco",
                table: "ConfiguracoesReserva");

            migrationBuilder.DropColumn(
                name: "HoraInicioAlmoco",
                table: "ConfiguracoesReserva");

            migrationBuilder.DropColumn(
                name: "IntervaloAlmocoMinutos",
                table: "ConfiguracoesReserva");

            migrationBuilder.RenameColumn(
                name: "IntervaloJantarMinutos",
                table: "ConfiguracoesReserva",
                newName: "IntervaloMinutos");

            migrationBuilder.RenameColumn(
                name: "HoraInicioJantar",
                table: "ConfiguracoesReserva",
                newName: "HoraInicio");

            migrationBuilder.RenameColumn(
                name: "HoraFimJantar",
                table: "ConfiguracoesReserva",
                newName: "HoraFim");
        }
    }
}
