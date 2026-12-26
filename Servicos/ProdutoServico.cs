using SistemaVendas.Entidades;
using SistemaVendas.Exceptions;
using SistemaVendas.Repositorios.Interfaces;
using SistemaVendas.Servicos.Interfaces;

namespace SistemaVendas.Servicos;

public class ProdutoServico : IProdutoServico
{
    private readonly IProdutoRepositorio _repositorio;
    public ProdutoServico(IProdutoRepositorio repositorio) => _repositorio = repositorio;

    public void CriarProduto(string nome, decimal preco, int estoque)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new NegocioException("Nome do produto é obrigatório.");
        if (preco <= 0) throw new NegocioException("Preço inválido.");
        if (estoque < 0) throw new NegocioException("Estoque não pode ser negativo.");
        _repositorio.Criar(new Produto { Nome = nome.Trim(), Preco = preco, Estoque = estoque });
    }

    public List<string> ListarProdutos() => _repositorio.Listar()
        .Select(p => $"ID: {p.Id} | {p.Nome} | Preço: {p.Preco:C2} | Estoque: {p.Estoque}").ToList();

    public Produto? BuscarPorId(int id) => _repositorio.BuscarPorId(id);

    public void DeletarProduto(int id)
{
    var produto = _repositorio.BuscarPorId(id);
    if (produto == null) 
        throw new SistemaVendas.Exceptions.NegocioException("Produto não encontrado.");

    _repositorio.Deletar(produto); // Chama o repositório para marcar como deletado
}
}