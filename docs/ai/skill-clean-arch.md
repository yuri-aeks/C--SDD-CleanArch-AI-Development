# Skill: Clean Architecture, Dapper, and Integrations

## 1. Strict Layer and Folder Structure
Respect the existing directory topology of the project:
- **Domain:** Zero external dependencies.
  - `Entities` folder: Used EXCLUSIVELY for classes mapping Database tables.
  - `Models` folder: Used EXCLUSIVELY for DTOs (Data Transfer Objects).
  - Contains also `Interfaces` and `Exceptions` folders.
- **Application:** Business logic orchestration. Contains `Queries`, `Services`, and `UseCases` folders. All validation logic must use `FluentValidation`.
- **Infrastructure:** Implements domain interfaces. Contains `Apis` (external integrations), `Data`, `Repositories`, and `Migrations` folders.
- **Presentation/API:** Orchestrates HTTP requests via `Controllers`. Contains `Handlers`, `Mappers`, and `Validators`. No business logic allowed here.

## 2. Data Persistence & Access Layer
- **Tooling:** Use **Dapper** for data access inside `Infrastructure/Repositories`, leveraging `IDbConnection`.
- **Prohibitions:** The use of Entity Framework Core, `DataSet`, `DataTable`, or embedded SQL logic strings inside the Domain or Controllers is strictly forbidden.
- **Mapping:** Avoid reflection-based libraries (like AutoMapper). Prefer manual mapping or source generators like Mapperly. All mapper configurations must reside within the **Presentation** layer.

## 3. External API Integrations
- **Tooling:** Use the **Flurl.Http** package inside `Infrastructure/Apis`.
- **Pattern:** Build requests using the fluent Builder pattern by chaining methods (e.g., `.WithHeaders()`, `.PostJsonAsync()`, `.ReceiveJson<T>()`).

## 4. AI Integrations (OpenAI)
- **Pattern:** Use Dependency Injection and the *Options* pattern to isolate API keys (never hardcode strings).
- **Isolation:** Keep the AI client (e.g., official `OpenAI` or `Microsoft.Extensions.AI` packages) wrapped inside its own domain interface, configured in its respective `DependencyInjection.cs`.

## 5. Mandatory Exception and Response Handling
- **Response Structure:** All API endpoints must strictly return the following wrapper format:
  ```csharp
  public class BaseResponse<T>
  {
      public IList<string>? Errors { get; set; }
      public T? Data { get; set; }
      public IList<string>? CustomData { get; set; }
  }