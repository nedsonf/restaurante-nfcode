using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestauranteNFcode.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ingredientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Alergeno = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItensCardapio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Preco = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Periodo = table.Column<int>(type: "int", nullable: false),
                    SugestaoDoChefe = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensCardapio", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    SenhaHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemCardapioIngredientes",
                columns: table => new
                {
                    IngredientesId = table.Column<int>(type: "int", nullable: false),
                    ItensCardapioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCardapioIngredientes", x => new { x.IngredientesId, x.ItensCardapioId });
                    table.ForeignKey(
                        name: "FK_ItemCardapioIngredientes_Ingredientes_IngredientesId",
                        column: x => x.IngredientesId,
                        principalTable: "Ingredientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemCardapioIngredientes_ItensCardapio_ItensCardapioId",
                        column: x => x.ItensCardapioId,
                        principalTable: "ItensCardapio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Enderecos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Logradouro = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Cep = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    Complemento = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Principal = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enderecos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enderecos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    PeriodoPedido = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ValorSubtotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ValorTaxaEntrega = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ValorTotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pedidos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    DataHoraReserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuantidadePessoas = table.Column<int>(type: "int", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Atendimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataSolicitacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PedidoId = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    NomeAplicativo = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    TaxaPercentualDiurna = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: true),
                    TaxaPercentualNoturna = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: true),
                    TaxaFixa = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    EnderecoEntregaId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atendimentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Atendimentos_Enderecos_EnderecoEntregaId",
                        column: x => x.EnderecoEntregaId,
                        principalTable: "Enderecos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Atendimentos_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PedidoItensCardapio",
                columns: table => new
                {
                    ItensCardapioId = table.Column<int>(type: "int", nullable: false),
                    PedidosId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidoItensCardapio", x => new { x.ItensCardapioId, x.PedidosId });
                    table.ForeignKey(
                        name: "FK_PedidoItensCardapio_ItensCardapio_ItensCardapioId",
                        column: x => x.ItensCardapioId,
                        principalTable: "ItensCardapio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PedidoItensCardapio_Pedidos_PedidosId",
                        column: x => x.PedidosId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ItensCardapio",
                columns: new[] { "Id", "Descricao", "Nome", "Periodo", "Preco", "SugestaoDoChefe" },
                values: new object[,]
                {
                    { 1, "Arroz, feijao, legumes salteados e frango grelhado.", "Executivo de Frango Grelhado", 1, 34.90m, true },
                    { 2, "Bife bovino acebolado, batata frita e arroz.", "Bife Acebolado com Fritas", 1, 39.90m, false },
                    { 3, "File a milanesa gratinado com queijo e molho de tomate.", "Parmegiana de Carne", 1, 46.50m, true },
                    { 4, "Tilapia fresca grelhada com legumes e pure de mandioquinha.", "Tilapia Grelhada com Legumes", 1, 43.90m, false },
                    { 5, "Feijao preto com carnes nobres, arroz, couve e laranja.", "Feijoada Completa Individual", 1, 45.00m, false },
                    { 6, "Picadinho ao molho da casa com arroz branco e farofa.", "Picadinho com Ovo Poche", 1, 36.50m, false },
                    { 7, "Estrogonofe cremoso com arroz e batata palha artesanal.", "Estrogonofe de Frango", 1, 37.90m, false },
                    { 8, "Nhoque artesanal de batata com molho sugo fresco.", "Nhoque ao Sugo com Manjericao", 1, 35.90m, false },
                    { 9, "File de frango crocante com pure de batatas e salada.", "File de Frango a Milanesa", 1, 33.50m, false },
                    { 10, "Arroz arboreo com mix de cogumelos e parmesao.", "Risoto de Cogumelos Frescos", 1, 41.00m, true },
                    { 11, "Lombo de salmao grelhado com pure rustico e salada.", "Salmao com Pure de Batata Doce", 1, 52.90m, true },
                    { 12, "Massa fresca com molho bolonhesa e bechamel.", "Lasanha Bolonhesa Artesanal", 1, 40.50m, false },
                    { 13, "Peixe cozido no leite de coco com arroz de coentro.", "Moqueca Baiana de Peixe", 1, 48.90m, false },
                    { 14, "Receita mineira tradicional com toque da casa.", "Frango com Quiabo e Angu", 1, 34.50m, false },
                    { 15, "Graos, legumes assados, homus e frango desfiado.", "Bowl Mediterraneo de Graos", 1, 32.90m, false },
                    { 16, "Costelinha assada com molho barbecue e batatas.", "Costelinha Suina Barbecue", 1, 44.00m, false },
                    { 17, "Massa italiana com pesto de manjericao e tomate seco.", "Penne ao Pesto com Tomate Seco", 1, 36.90m, false },
                    { 18, "Medalhao com molho madeira e arroz de amendoas.", "Medalhao de Mignon ao Madeira", 1, 54.90m, true },
                    { 19, "Pure de mandioca gratinado com carne seca desfiada.", "Escondidinho de Carne Seca", 1, 42.00m, false },
                    { 20, "Macarrao oriental com legumes frescos e molho especial.", "Yakisoba de Legumes e Frango", 1, 38.90m, false },
                    { 21, "Ravioli fresco ao molho de manteiga e salvia.", "Ravioli de Ricota e Espinafre", 2, 49.90m, true },
                    { 22, "Risoto ao bisque de camarao com toque citrico.", "Risoto de Camarao Cremoso", 2, 59.90m, true },
                    { 23, "Corte nobre grelhado com manteiga de ervas.", "Entrecot com Batatas Rusticas", 2, 63.00m, false },
                    { 24, "Lascas de bacalhau com batatas, cebola e ovos.", "Bacalhau a Gomes de Sa", 2, 66.90m, false },
                    { 25, "File mignon com molho de pimenta verde e arroz.", "File Mignon ao Poivre", 2, 68.50m, true },
                    { 26, "Polvo macio grelhado servido com arroz negro.", "Polvo Grelhado com Arroz Negro", 2, 74.00m, false },
                    { 27, "Burger alto com cheddar, bacon e fritas.", "Burger Artesanal Angus", 2, 45.90m, false },
                    { 28, "Gnocchi de batata ao creme trufado e parmesao.", "Gnocchi Trufado com Parmesao", 2, 57.90m, false },
                    { 29, "Talharim artesanal com molho de cogumelos secos.", "Talharim ao Molho Funghi", 2, 52.00m, false },
                    { 30, "Picanha fatiada com arroz biro-biro e farofa.", "Picanha na Chapa", 2, 62.90m, false },
                    { 31, "Paleta de cordeiro com cuscuz marroquino.", "Cordeiro Assado com Cuscuz", 2, 71.50m, false },
                    { 32, "Molho de tomate fresco, mussarela e manjericao.", "Pizza Artesanal Marguerita", 2, 48.00m, false },
                    { 33, "Massa de longa fermentacao com pepperoni.", "Pizza Artesanal Pepperoni", 2, 52.00m, false },
                    { 34, "Arroz espanhol com frutos do mar e legumes.", "Paella Valenciana Individual", 2, 69.90m, false },
                    { 35, "Lombo de atum com vegetais e molho oriental.", "Atum Selado com Gergelim", 2, 58.50m, true },
                    { 36, "Frango ao curry vermelho com arroz jasmine.", "Frango Thai com Curry e Coco", 2, 50.00m, false },
                    { 37, "Espaguete com guanciale, gema e queijo pecorino.", "Carbonara Classica", 2, 47.50m, false },
                    { 38, "Selecao de queijos, embutidos e pães artesanais.", "Tabua de Queijos e Embutidos", 2, 56.00m, false },
                    { 39, "Caldo encorpado de cebola com croutons e queijo.", "Sopa de Cebola Gratinada", 2, 39.00m, false },
                    { 40, "Ravioli recheado com ossobuco ao molho demi-glace.", "Ravioli de Ossobuco", 2, 64.50m, true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Atendimentos_EnderecoEntregaId",
                table: "Atendimentos",
                column: "EnderecoEntregaId");

            migrationBuilder.CreateIndex(
                name: "IX_Atendimentos_PedidoId",
                table: "Atendimentos",
                column: "PedidoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enderecos_UsuarioId",
                table: "Enderecos",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCardapioIngredientes_ItensCardapioId",
                table: "ItemCardapioIngredientes",
                column: "ItensCardapioId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidoItensCardapio_PedidosId",
                table: "PedidoItensCardapio",
                column: "PedidosId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_UsuarioId",
                table: "Pedidos",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_UsuarioId",
                table: "Reservas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Atendimentos");

            migrationBuilder.DropTable(
                name: "ItemCardapioIngredientes");

            migrationBuilder.DropTable(
                name: "PedidoItensCardapio");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "Enderecos");

            migrationBuilder.DropTable(
                name: "Ingredientes");

            migrationBuilder.DropTable(
                name: "ItensCardapio");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
