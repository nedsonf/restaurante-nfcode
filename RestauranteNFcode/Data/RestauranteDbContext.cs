using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Models;

namespace RestauranteNFcode.Data;

public class RestauranteDbContext(DbContextOptions<RestauranteDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Endereco> Enderecos => Set<Endereco>();
    public DbSet<ItemCardapio> ItensCardapio => Set<ItemCardapio>();
    public DbSet<Ingrediente> Ingredientes => Set<Ingrediente>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoItemSnapshot> PedidoItensSnapshot => Set<PedidoItemSnapshot>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<ConfiguracaoReserva> ConfiguracoesReserva => Set<ConfiguracaoReserva>();
    public DbSet<SugestaoDoDia> SugestoesDoDia => Set<SugestaoDoDia>();
    public DbSet<Atendimento> Atendimentos => Set<Atendimento>();
    public DbSet<AtendimentoPresencial> AtendimentosPresenciais => Set<AtendimentoPresencial>();
    public DbSet<AtendimentoDeliveryProprio> AtendimentosDeliveryProprio => Set<AtendimentoDeliveryProprio>();
    public DbSet<AtendimentoDeliveryAplicativo> AtendimentosDeliveryAplicativo => Set<AtendimentoDeliveryAplicativo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>()
            .HasIndex(usuario => usuario.Email)
            .IsUnique();

        modelBuilder.Entity<Pedido>()
            .HasOne(pedido => pedido.Atendimento)
            .WithOne(atendimento => atendimento.Pedido)
            .HasForeignKey<Atendimento>(atendimento => atendimento.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Atendimento>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<AtendimentoPresencial>("Presencial")
            .HasValue<AtendimentoDeliveryProprio>("DeliveryProprio")
            .HasValue<AtendimentoDeliveryAplicativo>("DeliveryAplicativo");

        modelBuilder.Entity<AtendimentoDeliveryProprio>()
            .HasOne(delivery => delivery.EnderecoEntrega)
            .WithMany()
            .HasForeignKey(delivery => delivery.EnderecoEntregaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AtendimentoDeliveryAplicativo>()
            .HasOne(delivery => delivery.EnderecoEntregaApp)
            .WithMany()
            .HasForeignKey(delivery => delivery.EnderecoEntregaAppId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ItemCardapio>()
            .Property(item => item.Ativo)
            .HasDefaultValue(true);

        modelBuilder.Entity<ItemCardapio>()
            .HasMany(item => item.Ingredientes)
            .WithMany(ingrediente => ingrediente.ItensCardapio)
            .UsingEntity(relacao => relacao.ToTable("ItemCardapioIngredientes"));

        modelBuilder.Entity<Pedido>()
            .HasMany(pedido => pedido.ItensCardapio)
            .WithMany(item => item.Pedidos)
            .UsingEntity(relacao => relacao.ToTable("PedidoItensCardapio"));

        modelBuilder.Entity<Pedido>()
            .HasMany(pedido => pedido.ItensSnapshot)
            .WithOne(itemSnapshot => itemSnapshot.Pedido)
            .HasForeignKey(itemSnapshot => itemSnapshot.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Reserva>()
            .HasIndex(reserva => new { reserva.NumeroMesa, reserva.DataHoraReserva })
            .IsUnique()
            .HasFilter("[NumeroMesa] IS NOT NULL");

        modelBuilder.Entity<ConfiguracaoReserva>()
            .Property(configuracao => configuracao.HoraInicioAlmoco)
            .HasColumnType("time");

        modelBuilder.Entity<ConfiguracaoReserva>()
            .Property(configuracao => configuracao.HoraFimAlmoco)
            .HasColumnType("time");

        modelBuilder.Entity<ConfiguracaoReserva>()
            .Property(configuracao => configuracao.HoraInicioJantar)
            .HasColumnType("time");

        modelBuilder.Entity<ConfiguracaoReserva>()
            .Property(configuracao => configuracao.HoraFimJantar)
            .HasColumnType("time");

        modelBuilder.Entity<ConfiguracaoReserva>()
            .HasData(new ConfiguracaoReserva
            {
                Id = 1,
                HoraInicioAlmoco = new TimeOnly(11, 0),
                HoraFimAlmoco = new TimeOnly(14, 0),
                IntervaloAlmocoMinutos = 30,
                HoraInicioJantar = new TimeOnly(18, 0),
                HoraFimJantar = new TimeOnly(22, 0),
                IntervaloJantarMinutos = 30
            });

        modelBuilder.Entity<ItemCardapio>()
            .HasData(ObterItensCardapioSeed());

        modelBuilder.Entity<SugestaoDoDia>()
            .HasOne(sugestao => sugestao.ItemCardapio)
            .WithMany()
            .HasForeignKey(sugestao => sugestao.ItemCardapioId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static IReadOnlyCollection<ItemCardapio> ObterItensCardapioSeed()
    {
        return
        [
            new() { Id = 1, Nome = "Executivo de Frango Grelhado", Descricao = "Arroz, feijao, legumes salteados e frango grelhado.", Preco = 34.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = true },
            new() { Id = 2, Nome = "Bife Acebolado com Fritas", Descricao = "Bife bovino acebolado, batata frita e arroz.", Preco = 39.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 3, Nome = "Parmegiana de Carne", Descricao = "File a milanesa gratinado com queijo e molho de tomate.", Preco = 46.50m, Periodo = Periodo.Almoço, SugestaoDoChefe = true },
            new() { Id = 4, Nome = "Tilapia Grelhada com Legumes", Descricao = "Tilapia fresca grelhada com legumes e pure de mandioquinha.", Preco = 43.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 5, Nome = "Feijoada Completa Individual", Descricao = "Feijao preto com carnes nobres, arroz, couve e laranja.", Preco = 45.00m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 6, Nome = "Picadinho com Ovo Poche", Descricao = "Picadinho ao molho da casa com arroz branco e farofa.", Preco = 36.50m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 7, Nome = "Estrogonofe de Frango", Descricao = "Estrogonofe cremoso com arroz e batata palha artesanal.", Preco = 37.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 8, Nome = "Nhoque ao Sugo com Manjericao", Descricao = "Nhoque artesanal de batata com molho sugo fresco.", Preco = 35.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 9, Nome = "File de Frango a Milanesa", Descricao = "File de frango crocante com pure de batatas e salada.", Preco = 33.50m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 10, Nome = "Risoto de Cogumelos Frescos", Descricao = "Arroz arboreo com mix de cogumelos e parmesao.", Preco = 41.00m, Periodo = Periodo.Almoço, SugestaoDoChefe = true },
            new() { Id = 11, Nome = "Salmao com Pure de Batata Doce", Descricao = "Lombo de salmao grelhado com pure rustico e salada.", Preco = 52.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = true },
            new() { Id = 12, Nome = "Lasanha Bolonhesa Artesanal", Descricao = "Massa fresca com molho bolonhesa e bechamel.", Preco = 40.50m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 13, Nome = "Moqueca Baiana de Peixe", Descricao = "Peixe cozido no leite de coco com arroz de coentro.", Preco = 48.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 14, Nome = "Frango com Quiabo e Angu", Descricao = "Receita mineira tradicional com toque da casa.", Preco = 34.50m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 15, Nome = "Bowl Mediterraneo de Graos", Descricao = "Graos, legumes assados, homus e frango desfiado.", Preco = 32.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 16, Nome = "Costelinha Suina Barbecue", Descricao = "Costelinha assada com molho barbecue e batatas.", Preco = 44.00m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 17, Nome = "Penne ao Pesto com Tomate Seco", Descricao = "Massa italiana com pesto de manjericao e tomate seco.", Preco = 36.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 18, Nome = "Medalhao de Mignon ao Madeira", Descricao = "Medalhao com molho madeira e arroz de amendoas.", Preco = 54.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = true },
            new() { Id = 19, Nome = "Escondidinho de Carne Seca", Descricao = "Pure de mandioca gratinado com carne seca desfiada.", Preco = 42.00m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 20, Nome = "Yakisoba de Legumes e Frango", Descricao = "Macarrao oriental com legumes frescos e molho especial.", Preco = 38.90m, Periodo = Periodo.Almoço, SugestaoDoChefe = false },
            new() { Id = 21, Nome = "Ravioli de Ricota e Espinafre", Descricao = "Ravioli fresco ao molho de manteiga e salvia.", Preco = 49.90m, Periodo = Periodo.Jantar, SugestaoDoChefe = true },
            new() { Id = 22, Nome = "Risoto de Camarao Cremoso", Descricao = "Risoto ao bisque de camarao com toque citrico.", Preco = 59.90m, Periodo = Periodo.Jantar, SugestaoDoChefe = true },
            new() { Id = 23, Nome = "Entrecot com Batatas Rusticas", Descricao = "Corte nobre grelhado com manteiga de ervas.", Preco = 63.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 24, Nome = "Bacalhau a Gomes de Sa", Descricao = "Lascas de bacalhau com batatas, cebola e ovos.", Preco = 66.90m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 25, Nome = "File Mignon ao Poivre", Descricao = "File mignon com molho de pimenta verde e arroz.", Preco = 68.50m, Periodo = Periodo.Jantar, SugestaoDoChefe = true },
            new() { Id = 26, Nome = "Polvo Grelhado com Arroz Negro", Descricao = "Polvo macio grelhado servido com arroz negro.", Preco = 74.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 27, Nome = "Burger Artesanal Angus", Descricao = "Burger alto com cheddar, bacon e fritas.", Preco = 45.90m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 28, Nome = "Gnocchi Trufado com Parmesao", Descricao = "Gnocchi de batata ao creme trufado e parmesao.", Preco = 57.90m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 29, Nome = "Talharim ao Molho Funghi", Descricao = "Talharim artesanal com molho de cogumelos secos.", Preco = 52.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 30, Nome = "Picanha na Chapa", Descricao = "Picanha fatiada com arroz biro-biro e farofa.", Preco = 62.90m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 31, Nome = "Cordeiro Assado com Cuscuz", Descricao = "Paleta de cordeiro com cuscuz marroquino.", Preco = 71.50m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 32, Nome = "Pizza Artesanal Marguerita", Descricao = "Molho de tomate fresco, mussarela e manjericao.", Preco = 48.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 33, Nome = "Pizza Artesanal Pepperoni", Descricao = "Massa de longa fermentacao com pepperoni.", Preco = 52.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 34, Nome = "Paella Valenciana Individual", Descricao = "Arroz espanhol com frutos do mar e legumes.", Preco = 69.90m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 35, Nome = "Atum Selado com Gergelim", Descricao = "Lombo de atum com vegetais e molho oriental.", Preco = 58.50m, Periodo = Periodo.Jantar, SugestaoDoChefe = true },
            new() { Id = 36, Nome = "Frango Thai com Curry e Coco", Descricao = "Frango ao curry vermelho com arroz jasmine.", Preco = 50.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 37, Nome = "Carbonara Classica", Descricao = "Espaguete com guanciale, gema e queijo pecorino.", Preco = 47.50m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 38, Nome = "Tabua de Queijos e Embutidos", Descricao = "Selecao de queijos, embutidos e pães artesanais.", Preco = 56.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 39, Nome = "Sopa de Cebola Gratinada", Descricao = "Caldo encorpado de cebola com croutons e queijo.", Preco = 39.00m, Periodo = Periodo.Jantar, SugestaoDoChefe = false },
            new() { Id = 40, Nome = "Ravioli de Ossobuco", Descricao = "Ravioli recheado com ossobuco ao molho demi-glace.", Preco = 64.50m, Periodo = Periodo.Jantar, SugestaoDoChefe = true }
        ];
    }
}
