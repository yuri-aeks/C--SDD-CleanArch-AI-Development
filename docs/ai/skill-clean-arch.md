# Skill: Clean Architecture, Dapper e Integrações

## 1. Estrutura Rigorosa de Camadas e Pastas
Respeite estritamente a topologia de diretórios já existente no projeto:
- **Domain:** Sem dependências externas.
  - Pasta `Entities`: Usada EXCLUSIVAMENTE para as classes que representam tabelas do Banco de Dados.
  - Pasta `Models`: Usada EXCLUSIVAMENTE para DTOs (Data Transfer Objects).
  - Contém também as pastas `Interfaces` e `Exceptions`.
- **Application:** Lógica de negócio e orquestração. Contém as pastas `Queries`, `Services`, `UseCases`. Validações devem usar `FluentValidation`.
- **Infrastructure:** Implementa as interfaces do domínio. Contém as pastas `Apis` (integrações externas), `Data`, `Repositories` e `Migrations`.
- **Presentation/API:** Apenas orquestra requisições via `Controllers`. Contém também `Handlers`, `Mappers` e `Validators`. Sem regras de negócio.

## 2. Persistência e Acesso a Dados
- **Ferramenta:** Utilize **Dapper** para acesso a dados nas classes dentro de `Infrastructure/Repositories`, aproveitando `IDbConnection`.
- **Proibições:** É estritamente proibido o uso de Entity Framework Core, `DataSet`, `DataTable` ou lógica SQL embutida no domínio ou controllers.
- **Mapeamento:** Evite bibliotecas baseadas em reflexão (AutoMapper). Prefira mapeamento manual ou geradores como Mapperly (os mappers ficam na camada Presentation).

## 3. Integração de APIs Externas
- **Ferramenta:** Utilize o pacote **Flurl.Http** (na pasta `Infrastructure/Apis`).
- **Padrão:** Construa requisições com o padrão Builder encadeando métodos fluentes (ex: `.WithHeaders()`, `.PostJsonAsync()`, `.ReceiveJson<T>()`).

## 4. Integrações com IA (OpenAI)
- **Padrão:** Utilize Injeção de Dependência e o padrão *Options* para isolar chaves de API (nunca coloque strings hardcoded no código).
- **Isolamento:** Mantenha o cliente de IA (ex: pacote oficial `OpenAI` ou `Microsoft.Extensions.AI`) envelopado em uma interface própria, configurado no `DependencyInjection.cs` respectivo.

## 5. Tratamento de Exceções e Respostas (Obrigatório)
- **Estrutura de Retorno:** Todas as APIs devem retornar estritamente:
  ```csharp
  public class BaseResponse<T>
  {
      public IList<string>? Errors { get; set; }
      public T? Data { get; set; }
      public IList<string>? CustomData { get; set; }
  }
  ```
- **Proibido try/catch em Controllers:** Não utilize `try/catch` manuais na camada Presentation para lidar com erros de negócio. Exceções e erros do FluentValidation devem ser interceptados por um `IExceptionHandler` global e formatados no `BaseResponse<T>` devolvendo HTTP 400.