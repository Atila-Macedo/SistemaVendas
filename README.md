# Sistema de Vendas

Aplicação de console em C# para controlar produtos, estoque e pedidos, com os dados salvos em SQLite.

## Funcionalidades

- Cadastrar, listar e excluir produtos
- Criar pedidos com vários itens e escolher o pagamento (dinheiro, Pix ou cartão)
- Marcar pedidos como entregues
- Cancelar pedidos e devolver os itens ao estoque

O pedido e a baixa no estoque são salvos juntos. Se algum item for inválido, nada é alterado.

## Tecnologias

- C# e .NET 8
- Entity Framework Core 8, com migrations
- SQLite

## Como executar

É preciso ter o [SDK do .NET](https://dotnet.microsoft.com/download) 8 ou mais recente.

```bash
git clone https://github.com/Atila-Macedo/SistemaVendas.git
cd SistemaVendas
dotnet run
```

O arquivo `vendas.db` é criado automaticamente na primeira execução.

## Estrutura

| Pasta | Responsabilidade |
|---|---|
| `Menus` | Telas do console |
| `Servicos` | Regras de negócio |
| `Repositorios` | Acesso aos dados |
| `Entidades` | Produto, Pedido e ItemPedido |
| `BancoConfig` | Contexto do Entity Framework |
| `Configuracao` | Montagem das dependências |
| `Migrations` | Histórico da estrutura do banco |
