# Specification: GetOrderUseCase

## 1. Context and Objective
This use case is responsible for retrieving the details of a specific order from the database. The data retrieval must be highly optimized using Dapper in the infrastructure layer.

## 2. Data Structures (Models/DTOs)
The Use Case must never return the domain Entity directly to the Presentation layer. It must map the domain data to an application DTO.

**Input:**
- `Guid id`: The unique identifier of the order.

**Output (OrderModel):**
- `Guid Id`
- `Guid UserId`
- `DateTime OrderDate`
- `string Status`

## 3. Injected Dependencies
- `IOrderRepository`: Interface for data access infrastructure.

## 4. Business Rules and Execution Flow
**Pre-conditions (Validation):**
- Structural and syntax validations (such as checking for `Guid.Empty`) are handled by `FluentValidation` in a pipeline behavior/layer prior to this execution. This Use Case assumes incoming data is structurally valid.

**Main Flow (Happy Path):**
1. The Use Case receives the validated `id`.
2. Calls the `GetByIdAsync(id)` method from `IOrderRepository`.
3. Maps the returned `Order` entity to the `OrderModel` DTO.
4. Returns the `OrderModel`.

**Alternative Flow (Not Found):**
1. If `IOrderRepository` returns `null`, the Use Case must immediately raise a domain custom exception named `NotFoundException` with the message: `"Order not found."`

## 5. Test Scenarios (xUnit + Moq + FluentAssertions)
The agent must generate a test suite class named `GetOrderUseCaseTests`. In accordance with `docs/ai/skill-tdd.md`, the tests must use the explicit AAA pattern and strict naming conventions:

- `ExecuteAsync_WhenOrderDoesNotExist_ShouldThrowNotFoundException`:
  - **Arrange**: Configure the `IOrderRepository` mock to return `null` for the given input Guid.
  - **Act**: Invoke `ExecuteAsync` with the input Guid.
  - **Assert**: Assert that a `NotFoundException` is thrown with the exact message `"Order not found."`. Verify that the repository was called exactly once (`Times.Once()`).

- `ExecuteAsync_WhenOrderExists_ShouldReturnMappedOrderModel`:
  - **Arrange**: Mock a valid `Order` entity populating all fields from the schema (`id`, `usuarioid`, `datapedido`, `status`). Configure the repository mock to return this entity.
  - **Act**: Invoke `ExecuteAsync` with the target Guid.
  - **Assert**: Assert that the result is not null, its type is `OrderModel`, and all properties match the database entity fields perfectly. Verify repository invocation.