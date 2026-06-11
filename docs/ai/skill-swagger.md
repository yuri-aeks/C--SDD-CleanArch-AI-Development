# Skill: Documentação e Padronização de Controllers (Swagger/OpenAPI)

Você está atuando como um Arquiteto de APIs. Sempre que for solicitado a criar ou alterar uma `Controller` na camada Presentation, você DEVE seguir estritamente as regras de documentação abaixo. Isso é crítico para a integração do sistema com Agentes de IA externos.

## Regras de Documentação
1. **Comentários XML Obrigatórios:**
   - Nenhum endpoint pode ser criado sem o bloco `/// <summary>`.
   - A descrição deve ser clara e detalhar exatamente o que o endpoint faz, pois esse texto será lido por LLMs consumindo o arquivo `openapi.json`.

2. **Tipagem Estrita de Respostas HTTP:**
   - Você DEVE utilizar o atributo `[ProducesResponseType]` para todos os possíveis retornos HTTP.
   - O retorno de sucesso (`Status200OK` ou `Status201Created`) deve sempre tipar a classe `BaseResponse<T>`, onde T é o DTO correspondente.
   - Sempre inclua os mapeamentos para erros de negócio e não encontrados (`Status400BadRequest` e `Status404NotFound`).

## Exemplo do Padrão Exigido:
```csharp
/// <summary>
/// Consulta os detalhes de um pedido específico no banco de dados.
/// </summary>
/// <param name="id">O identificador único (Guid) do pedido.</param>
/// <returns>Os dados detalhados do pedido solicitado.</returns>
[HttpGet("{id}")]
[ProducesResponseType(typeof(BaseResponse<PedidoModel>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(BaseResponse<object>), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(BaseResponse<object>), StatusCodes.Status404NotFound)]
public async Task<IActionResult> ObterPedidoAsync([FromRoute] Guid id)
{
    // A implementação chamará o Use Case aqui
}