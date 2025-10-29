namespace SysMarket;

internal class Util
{
    public static string LerStringValida()
    {
        string? entrada = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(entrada))
        {
            Console.Write("  Entrada inválida. Por favor, digite um valor válido: ");
            entrada = Console.ReadLine();
        }
        return entrada!;
    }

    public static decimal LerDecimalValido()
    {
        string? entrada = Console.ReadLine();
        while (true)
        {
            if (!string.IsNullOrWhiteSpace(entrada) && decimal.TryParse(entrada, out decimal resultado) && resultado >= 0)
                return resultado;

            Console.Write("  Entrada inválida. Digite um número decimal maior ou igual a 0: ");
            entrada = Console.ReadLine();
        }
    }

    public static int LerIntValido()
    {
        string? entrada = Console.ReadLine();
        while (true)
        {
            if (!string.IsNullOrWhiteSpace(entrada) && int.TryParse(entrada, out int resultado) && resultado >= 0)
                return resultado;

            Console.Write("  Entrada inválida. Digite um número inteiro maior ou igual a 0: ");
            entrada = Console.ReadLine();
        }
    }

    public static float LerFloatValido()
    {
        string? entrada = Console.ReadLine();
        entrada = entrada?.Replace('.', ',');
        while (true)
        {
            if (!string.IsNullOrWhiteSpace(entrada) && float.TryParse(entrada, out float resultado) && resultado >= 0)
                return resultado;

            Console.Write("  Entrada inválida. Digite um número maior ou igual a 0: ");
            entrada = Console.ReadLine();
        }
    }
}
