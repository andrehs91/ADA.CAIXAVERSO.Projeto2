using Microsoft.EntityFrameworkCore;
using SysMarket.Data;
using SysMarket.Enums;
using SysMarket.Models;

namespace SysMarket;

internal class Supermercado(AppDbContext db)
{
    private readonly AppDbContext _db = db;
    private readonly string _erroAcessoNegado = "Acesso Negado: Você não tem permissão para usar esta funcionalidade.";

    public void CadastrarProduto()
    {
        Console.WriteLine("\n===== Cadastro de Novo Produto =====");
        Console.Write("Tipo de produto (1-Comum, 2-Com Desconto, 3-Pesável): ");
        int tipo = Util.LerIntValido();
        if (tipo < 1 || tipo > 3)
        {
            Console.WriteLine("Tipo de produto inválido.");
            return;
        }
        Medidas medida = tipo == 3 ? Medidas.Peso : Medidas.Unidade;
        string descricaoMedida = tipo == 3 ? "kilograma" : "unidade";

        Console.Write("Nome do produto: ");
        string nome = Util.LerStringValida();

        Console.Write($"Preço do produto por {descricaoMedida}: ");
        decimal preco = Util.LerDecimalValido();

        Produto produto = new(nome, medida, preco);

        bool produtoConfigurado = false;
        while (!produtoConfigurado)
        {
            try
            {
                Console.Write($"Quantidade em estoque do produto em {produto.ObterDescricaoMedida()}s: ");
                produto.InformarQuantidadeEmEstoque(Util.LerFloatValido());

                if (tipo == 2)
                {
                    Console.Write("Percentual de desconto (ex: 0,10 ou 0.10 para 10%): ");
                    produto.InformarPercentualDesconto(Util.LerFloatValido());
                }

                produtoConfigurado = true;
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Tente novamente.");
            }
        }

        try
        {
            _db.Produtos.Add(produto);
            _db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("\nErro: Um produto com o mesmo nome já foi cadastrado.");
        }
    }

    public void ListarProdutos()
    {
        Console.WriteLine("\n===== Lista de Produtos Disponíveis =====");
        var produtos = _db.Produtos.ToList();
        foreach (var produto in produtos)
        {
            if (produto.QuantidadeEmEstoque > 0)
            {
                Console.WriteLine($"Id: {produto.Id}, Produto: {produto.Nome}, Preço: R$ {produto.Preco:N2}, Quantidade em estoque: {produto.QuantidadeEmEstoque} {produto.ObterDescricaoMedida()}s");
            }
        }
    }

    private Produto? BuscarProdutoPeloNome(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            return null;
        }

        var produtos = _db.Produtos.ToList();
        foreach (var produto in produtos)
        {
            if (nome.Equals(produto.Nome, StringComparison.CurrentCultureIgnoreCase) && produto.QuantidadeEmEstoque > 0)
            {
                return produto;
            }
        }

        return null;
    }

    public void RealizarVenda()
    {
        Console.WriteLine("\n===== Realizar Venda =====");
        ListarProdutos();

        Venda venda = new();

        bool finalizar = false;
        while (!finalizar)
        {
            Console.WriteLine("Informe o nome ou o ID do produto para adicionar ou 'F' para finalizar a venda! ");
            string entrada = Util.LerStringValida();

            if (entrada.Equals("F", StringComparison.CurrentCultureIgnoreCase))
            {
                finalizar = true;
            }
            else
            {
                Produto? produto = null;
                if (int.TryParse(entrada, out int id))
                {
                    produto = _db.Produtos.FirstOrDefault(p => p.Id == id);
                }
                else
                {
                    produto = BuscarProdutoPeloNome(entrada);
                }

                if (produto != null)
                {
                    Console.Write("Informe a quantidade desejada: ");
                    float quantidade = Util.LerFloatValido();

                    produto.DeduzirEstoque(quantidade);

                    venda.Itens.Add(new Item()
                    {
                        ProdutoId = produto.Id,
                        Quantidade = quantidade,
                        Preco = produto.CalcularPreco(),
                    });

                    Console.WriteLine($"Item adicionado a venda: {produto.Nome}");
                }
                else
                {
                    Console.WriteLine("Produto não encontrado.");
                }
            }
        }

        if (venda.Itens.Count > 0)
        {
            venda.DefinirValorTotal();
            _db.Vendas.Add(venda);
            _db.SaveChanges();
        }
    }

    public void VerRelatorio(Usuario usuario)
    {
        if (usuario.TemPermissaoParaVerRelatorio())
        {
            var vendas = _db.Vendas
                .Include(v => v.Itens)
                .ThenInclude(i => i.Produto)
                .ToList();

            decimal valorTotal = vendas.Sum(x => x.ValorTotal);
            Console.WriteLine($"\nO total acumulado de vendas é {valorTotal}.");
            vendas.ForEach(venda =>
            {
                Console.WriteLine($"\nData e Hora: {venda.DataHora}, Valor Total: {venda.ValorTotal}, Itens:");
                foreach (var item in venda.Itens)
                {
                    Console.WriteLine($"- Produto: {item.Produto.Nome}, Preço: R$ {item.Preco:N2}, Quantidade: {item.Quantidade} {item.Produto.ObterDescricaoMedida()}s");
                }
            });
        }
        else
        {
            Console.WriteLine(_erroAcessoNegado);
        }
    }

    public void EditarEstoque(Usuario usuario)
    {
        if (usuario.TemPermissaoParaEditarEstoque())
        {
            Console.Write("Informe o ID do produto: ");
            int id = Util.LerIntValido();
            Produto? produto = _db.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null)
            {
                float quantidadeAntiga = produto.QuantidadeEmEstoque;

                Console.Write("Informe a quantidade: ");
                float quantidadeNova = Util.LerFloatValido();

                produto.QuantidadeEmEstoque = quantidadeNova;
                _db.SaveChanges();

                Console.WriteLine($"Quantidade em estoque alterada de {quantidadeAntiga} para {quantidadeNova}.");
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }
        }
        else
        {
            Console.WriteLine(_erroAcessoNegado);
        }
    }

    public void ExcluirProduto(Usuario usuario)
    {
        if (usuario.TemPermissaoParaExcluirProduto())
        {
            Console.Write("Informe o ID do produto: ");
            int id = Util.LerIntValido();
            Produto? produto = _db.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null)
            {
                try
                {
                    _db.Produtos.Remove(produto);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    Console.WriteLine("\nErro: Produto já foi vendido, por isso não pode ser excluído.");
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("\nErro: Produto já foi vendido, por isso não pode ser excluído.");
                }
            }
            else
            {
                Console.WriteLine("\nProduto não encontrado.");
            }
        }
        else
        {
            Console.WriteLine(_erroAcessoNegado);
        }
    }
}
