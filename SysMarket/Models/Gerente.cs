namespace SysMarket.Models;

internal class Gerente(string nome) : Usuario(nome)
{
    public override bool TemPermissaoParaVerRelatorio()
    {
        return true;
    }

    public override bool TemPermissaoParaEditarEstoque()
    {
        return true;
    }

    public override bool TemPermissaoParaExcluirProduto()
    {
        return true;
    }
}
