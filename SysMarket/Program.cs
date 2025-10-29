using SysMarket;
using SysMarket.Data;
using SysMarket.Models;

using AppDbContext db = new();
db.Database.EnsureCreated();

Supermercado supermercado = new(db);
Usuario usuario;

Console.WriteLine("Iniciando o Sistema do Supermercado");
Console.WriteLine("===================================");
Console.WriteLine("Favor informar o tipo do usuário: 1 - Funcionário, 2 - Gerente");
Console.Write("Tipo do usuario: ");
string tipoUsuario = Util.LerStringValida();

if (tipoUsuario == "2")
{
    usuario = new Gerente("Gerente");
}
else
{
    usuario = new Funcionario("Funcionário");
}

bool sair = false;
while (!sair)
{
    Console.Clear();
    Console.WriteLine("===== Menu Principal =====");
    Console.WriteLine("1 - Cadastrar Produto");
    Console.WriteLine("2 - Listar Produtos");
    Console.WriteLine("3 - Realizar Venda");
    Console.WriteLine("4 - Exibir Relatório de Vendas");
    Console.WriteLine("5 - Editar Estoque de um Produto");
    Console.WriteLine("6 - Excluir um Produto");
    Console.WriteLine("7 - Sair");
    Console.Write("Escolha uma opção: ");

    int entrada = Util.LerIntValido();
    switch (entrada)
    {
        case 1:
            supermercado.CadastrarProduto();
            break;
        case 2:
            supermercado.ListarProdutos();
            break;
        case 3:
            supermercado.RealizarVenda();
            break;
        case 4:
            supermercado.VerRelatorio(usuario);
            break;
        case 5:
            supermercado.EditarEstoque(usuario);
            break;
        case 6:
            supermercado.ExcluirProduto(usuario);
            break;
        case 7:
            sair = true;
            break;
        default:
            Console.WriteLine("Opção inválida. Tente Novamente!");
            break;
    }
    Console.WriteLine("\nPressione qualquer tecla para continuar.");
    Console.ReadKey();
}
