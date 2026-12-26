using SistemaVendas.Entidades;
using SistemaVendas.Exceptions;
using SistemaVendas.Servicos.Interfaces;
using SistemaVendas.Repositorios.Interfaces;

namespace SistemaVendas.Servicos;

public class PedidoServico : IPedidoServico
{
    private readonly IPedidoRepositorio _pedidoRepo;
    private readonly IProdutoServico _produtoServico;

    public PedidoServico(IPedidoRepositorio pedidoRepo, IProdutoServico produtoServico)
    {
        _pedidoRepo = pedidoRepo;
        _produtoServico = produtoServico;
    }

    public void CriarPedido(string nomeCliente, string enderecoEntrega, string tipoPagamento, List<(int produtoId, int quantidade)> itens)
    {
        if (string.IsNullOrWhiteSpace(nomeCliente))
            throw new NegocioException("Nome do cliente é obrigatório.");

        if (string.IsNullOrWhiteSpace(enderecoEntrega))
            throw new NegocioException("Endereço de entrega é obrigatório.");

        if (string.IsNullOrWhiteSpace(tipoPagamento))
            throw new NegocioException("Tipo de pagamento é obrigatório.");

        if (itens == null || !itens.Any())
            throw new NegocioException("O pedido deve conter pelo menos um item.");

        var pedido = new Pedido
        {
            NomeCliente = nomeCliente.Trim(),
            EnderecoEntrega = enderecoEntrega.Trim(),
            TipoPagamento = tipoPagamento.Trim(),
            Entregue = false
        };

        // Valida tudo antes de mexer no estoque, para um item inválido não deixar baixa pela metade.
        // Agrupa por produto porque o mesmo item pode ter sido adicionado mais de uma vez.
        foreach (var grupo in itens.GroupBy(i => i.produtoId))
        {
            var produto = _produtoServico.BuscarPorId(grupo.Key);

            if (produto == null)
                throw new NegocioException($"Produto com ID {grupo.Key} não encontrado.");

            if (grupo.Any(i => i.quantidade <= 0))
                throw new NegocioException("Quantidade deve ser maior que zero.");

            var quantidade = grupo.Sum(i => (long)i.quantidade);
            if (quantidade > produto.Estoque)
                throw new NegocioException($"Estoque insuficiente de {produto.Nome}. Disponível: {produto.Estoque}.");

            pedido.SubTotal += quantidade * produto.Preco;
            pedido.Itens.Add(new ItemPedido
            {
                Produto = produto,
                Quantidade = (int)quantidade,
                PrecoUnitario = produto.Preco
            });
        }

        foreach (var item in pedido.Itens)
            item.Produto.Estoque -= item.Quantidade;

        _pedidoRepo.Criar(pedido); // Pedido e estoque são salvos juntos
    }

    public List<string> ListarPedidos()
    {
        return _pedidoRepo.Listar()
            .Select(p =>
                $"Pedido {p.Id} | Cliente: {p.NomeCliente} | Total: R$ {p.SubTotal:F2} | Entregue: {(p.Entregue ? "Sim" : "Não")}")
            .ToList();
    }

    public void MarcarComoEntregue(int pedidoId)
    {
        var pedido = _pedidoRepo.BuscarPorId(pedidoId);

        if (pedido == null)
            throw new NegocioException("Pedido não encontrado.");

        if (pedido.Entregue)
            throw new NegocioException("Pedido já foi entregue.");

        _pedidoRepo.MarcarComoEntregue(pedido);
    }

    public void CancelarPedido(int id)
    {
        var pedido = _pedidoRepo.BuscarPorId(id);
        if (pedido == null)
            throw new NegocioException("Pedido não encontrado ou já cancelado.");

        foreach (var item in pedido.Itens)
            item.Produto.Estoque += item.Quantidade;

        _pedidoRepo.Cancelar(pedido); // Cancelamento e estoque são salvos juntos
    }
}
