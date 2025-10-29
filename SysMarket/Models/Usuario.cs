namespace SysMarket.Models;

internal abstract class Usuario(string nome)
{
    public string Nome { get; private set; } = nome;

    public virtual bool TemPermissaoParaVerRelatorio()
    {
        return false;
    }

    public virtual bool TemPermissaoParaEditarEstoque()
    {
        return false;
    }

    public virtual bool TemPermissaoParaExcluirProduto()
    {
        return false;
    }
}
