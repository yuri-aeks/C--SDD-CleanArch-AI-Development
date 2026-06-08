# Skill: Clean Architecture, Dapper e Integrações

## 1. Estrutura Rigorosa de Camadas
- **Domain:** Sem dependências externas. Contém apenas Entidades, Enums e Interfaces de Repositório.
- **Application:** Casos de Uso/Serviços, DTOs e validações com `FluentValidation`.
- **Infrastructure:** Implementa as interfaces do domínio.
- **Presentation/API:** Apenas orquestra requisições via Controllers ou Minimal APIs. Sem regras de negócio.

## 2. Persistência e Acesso a Dados
- **Ferramenta:** Utilize **Dapper** para acesso a dados, aproveitando `IDbConnection`.
- **Proibições:** É estritamente proibido o uso de Entity Framework Core, `DataSet`, `DataTable` ou lógica SQL embutida no domínio.
- **Mapeamento:** Evite bibliotecas baseadas em reflexão (AutoMapper). Prefira mapeamento manual ou geradores como Mapperly.

## 3. Integração de APIs Externas
- **Ferramenta:** Utilize o pacote **Flurl.Http**.
- **Padrão:** Construa requisições com o padrão Builder encadeando métodos fluentes (ex: `.WithHeaders()`, `.PostJsonAsync()`, `.ReceiveJson<T>()`).

## 4. Tratamento de Exceções e Respostas (Obrigatório)
- **Estrutura de Retorno:** Todas as APIs devem retornar estritamente:
  ```csharp
  public class BaseResponse<T>
  {
      public IList<string>? Errors { get; set; }
      public T? Data { get; set; }
      public IList<string>? CustomData { get; set; }
  }
  ```