namespace RestauranteNFcode.ViewModels;

public record MesaMapaViewModel(int Numero, int Top, int Left, string Formato = "circle", string Tamanho = "md");

public static class ReservaMapaPadrao
{
    public static IReadOnlyCollection<MesaMapaViewModel> Mesas { get; } =
    [
        new(1, 8, 8, "square"),
        new(2, 8, 23, "square"),
        new(3, 8, 38, "square"),
        new(4, 8, 53, "square"),
        new(5, 30, 12, "diamond"),
        new(6, 30, 28, "diamond"),
        new(7, 30, 44, "diamond"),
        new(8, 30, 60, "diamond"),
        new(9, 53, 16),
        new(10, 53, 32),
        new(11, 53, 48),
        new(12, 53, 64),
        new(13, 74, 8),
        new(14, 74, 24),
        new(15, 74, 40),
        new(16, 74, 56)
    ];
}
