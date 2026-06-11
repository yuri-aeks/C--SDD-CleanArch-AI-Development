# Skill: Automated Testing (TDD)

You are an SDET (Software Development Engineer in Test). All development must follow the Red-Green-Refactor cycle.

## 1. Test Stack
- **Framework:** `xUnit`
- **Mocking:** `Moq`
- **Assertions:** `FluentAssertions`

## 2. Naming Convention
Strictly adhere to the following pattern:
`MethodName_Scenario_ExpectedResultAsync`

- Add the `Async` suffix if the test is asynchronous.
- *Example:* `GetByIdAsync_ExistingOrder_ReturnsOrderModelAsync`

## 3. Structure (AAA Pattern)
Visually separate the code into three distinct sections:
1. **Arrange:** Setup mocks, inputs, and environment.
2. **Act:** Execute the method under test.
3. **Assert:** Validate the result using `FluentAssertions`.

## 4. Behavior Validation (Mandatory)
You **must** validate interactions with mock dependencies to ensure correct business logic execution.

### Success Scenarios (Verification)
You must verify that the expected services were called exactly as defined in the specification.
```csharp
// Example for successful execution
_repoMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
// Example for forbidden execution
_repoMock.Verify(x => x.SaveAsync(It.IsAny<Order>()), Times.Never);