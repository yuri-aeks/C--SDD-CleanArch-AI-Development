# Skill: API Standardization & OpenAPI

You are an API Architect. When creating or modifying `Controllers` in Presentation, enforce these standards for LLM-compatible OpenAPI documentation.

## 1. Documentation Requirements
- **Summary:** Every endpoint must have a `/// <summary>` tag. Describe exactly what the endpoint does, as this is the primary context for AI consumption.
- **Typing:** Use `[ProducesResponseType]` for all HTTP status codes (200, 201, 400, 404).
- **Standardization:** Success returns (`200`/`201`) must always wrap the DTO in `BaseResponse<T>`. Error returns must wrap `object` in `BaseResponse<object>`.

## 2. Implementation Pattern
```csharp
/// <summary>
/// Retrieves detailed information for a specific order.
/// </summary>
/// <param name="id">The unique identifier of the order.</param>
/// <returns>The requested order details.</returns>
[HttpGet("{id}")]
[ProducesResponseType(typeof(BaseResponse<OrderModel>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(BaseResponse<object>), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(BaseResponse<object>), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id)
{
    // Implementation
}