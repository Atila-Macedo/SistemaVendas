using SistemaVendas.Entidades;

namespace SistemaVendas.Servicos.Interfaces;

public interface IProdutoServico
{
    void CriarProduto(string nome, decimal preco, int estoque);
    List<string> ListarProdutos();
    Produto? BuscarPorId(int id);
    // ADICIONE ESTA LINHA:
    void DeletarProduto(int id); 
}