# Specification: ObterPedidoUseCase

## 1. Contexto e Objetivo
Este caso de uso é responsável por consultar os detalhes de um pedido específico no banco de dados. A leitura deve ser otimizada utilizando Dapper na camada de infraestrutura. 

## 2. Estruturas de Dados (Models/DTOs)
O Use Case não deve retornar a `Entity` do domínio diretamente para a Presentation. Ele deve retornar um DTO.

**Entrada (Input):**
- `Guid PedidoId`: Identificador único do pedido.

**Saída (Output - PedidoModel):**
- `Guid Id`
- `Guid UsuarioId`
- `DateTime DataPedido`
- `string Status`

## 3. Dependências Injetadas
- `IPedidoRepository`: Interface do repositório para acesso a dados.

## 4. Regras de Negócio e Fluxo de Execução
**Fluxo Principal (Happy Path):**
1. O Use Case recebe o `PedidoId`.
2. O Use Case valida se o `PedidoId` é um Guid vazio (Empty). Se for, lança uma `ArgumentException`.
3. Chama o método `ObterPorIdAsync(id)` do `IPedidoRepository`.
4. Mapeia a entidade `Pedido` retornada para o DTO `PedidoModel`.
5. Retorna o `PedidoModel`.

**Fluxo Alternativo (Not Found):**
1. Se o `IPedidoRepository` retornar `null`, o Use Case deve lançar uma exceção de domínio personalizada chamada `NotFoundException` com a mensagem "Pedido não encontrado.".

## 5. Cenários de Teste (xUnit + Moq + FluentAssertions)
O agente deve gerar uma classe de teste chamada `ObterPedidoUseCaseTests` cobrindo os seguintes cenários:

- `ExecuteAsync_IdVazio_LancaArgumentExceptionAsync`: 
  - Arrange: Passar um `Guid.Empty`.
  - Assert: Deve lançar `ArgumentException`. O repositório (`Times.Never()`) não pode ser chamado.
- `ExecuteAsync_PedidoNaoEncontrado_LancaNotFoundExceptionAsync`:
  - Arrange: Configurar o mock do repositório para retornar `null`.
  - Assert: Deve lançar `NotFoundException` e o repositório deve ser chamado exatamente uma vez (`Times.Once()`).
- `ExecuteAsync_PedidoExistente_RetornaPedidoModelAsync`:
  - Arrange: Configurar o mock do repositório para retornar uma entidade `Pedido` válida.
  - Assert: O resultado não deve ser nulo. O mapeamento para `PedidoModel` deve conter os mesmos dados da entidade mockada.