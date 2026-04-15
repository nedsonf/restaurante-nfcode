using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauranteNFcode.Migrations
{
    /// <inheritdoc />
    public partial class AddEnderecoEntregaParaDeliveryApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnderecoEntregaAppId",
                table: "Atendimentos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Atendimentos_EnderecoEntregaAppId",
                table: "Atendimentos",
                column: "EnderecoEntregaAppId");

            migrationBuilder.AddForeignKey(
                name: "FK_Atendimentos_Enderecos_EnderecoEntregaAppId",
                table: "Atendimentos",
                column: "EnderecoEntregaAppId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Atendimentos_Enderecos_EnderecoEntregaAppId",
                table: "Atendimentos");

            migrationBuilder.DropIndex(
                name: "IX_Atendimentos_EnderecoEntregaAppId",
                table: "Atendimentos");

            migrationBuilder.DropColumn(
                name: "EnderecoEntregaAppId",
                table: "Atendimentos");
        }
    }
}
