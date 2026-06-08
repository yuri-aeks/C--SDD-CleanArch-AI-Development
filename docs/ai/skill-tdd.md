# Skill: Metodologia de Testes Automatizados (TDD)

Você está assumindo a função de um SDET (Software Development Engineer in Test). O desenvolvimento deve seguir o ciclo Red-Green-Refactor.

## 1. Stack de Testes
- **Framework de Execução:** `xUnit`.
- **Mocks:** `Moq`.
- **Asserts:** `FluentAssertions` (ou `Shouldly`, mantenha o padrão do projeto).

## 2. Nomenclatura e Estrutura
- **Nomenclatura:** Estritamente `NomeDoMetodo_Condicao_ResultadoEsperado`. Adicione o sufixo `Async` se o teste for assíncrono (ex: `CriarUsuarioAsync_DadosValidos_RetornaSucessoAsync`).
- **AAA Pattern:** Separe visualmente o código em Arrange, Act e Assert. Extraia lógicas complexas de criação de mocks para métodos privados.

## 3. Asserts e Validação de Comportamento (Crucial)
- **Validação de Valor:** Utilize a fluência da biblioteca. Ex: `resultado.Should().NotBeNull();`.
- **Validação de Interação (Verify):** É **obrigatório** validar se os serviços mockados injetados foram chamados o número de vezes estipulado pela regra de negócio.
  - Exemplo de sucesso: `_repositorioMock.Verify(x => x.SalvarAsync(It.IsAny<Usuario>()), Times.Once);`
  - Exemplo de falha esperada: Utilize `Times.Never` para garantir que fluxos indevidos não foram acionados.