<div align="center">

# SharpGuard

**Idiomatic C# primitives for results, errors and guard clauses.**

[![CI](https://img.shields.io/github/actions/workflow/status/lovinglovey/SharpGuard/main/ci.yml?label=CI&style=flat-square)](https://github.com/lovinglovey/SharpGuard/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/lovinglovey/SharpGuard?label=License&style=flat-square)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%209.0%20%7C%2010.0-512BD4?style=flat-square)](https://dotnet.microsoft.com/)

Zero dependencies. Nullable enabled. Fully tested.

</div>

---

## Why

Two patterns show up in nearly every .NET codebase I have worked on:

1. **Returning a value that might not exist** — and then either throwing a bare
   `Exception` or returning `null` and hoping the caller checks.
2. **Validating arguments at the top of a method** — and losing the parameter name in
   the process, so the stack trace says `NullReferenceException` three frames deep.

SharpGuard gives both a first-class, explicit representation.

---

## Install

```bash
dotnet add package SharpGuard
```

> **Note** — the NuGet package is not published yet. Build it locally with
> `dotnet pack src/SharpGuard/SharpGuard.csproj -c Release`, or clone and reference the
> project directly.

---

## Result

Use `Result<T>` for **expected** outcomes. Reserve exceptions for genuinely exceptional
situations.

```csharp
using SharpGuard;

public sealed class OrderService
{
    public async Task<Result<Order>> GetAsync(Guid id, CancellationToken ct)
    {
        var order = await _repository.FindAsync(id, ct);

        return order is not null
            ? Result<Order>.Success(order)
            : Result<Order>.Failure("order.not_found", $"Order {id} was not found.");
    }
}
```

### Handling the result

```csharp
var result = await service.GetAsync(id, ct);

if (result.IsFailure)
{
    logger.LogWarning("Lookup failed: {Code}", result.Error!.Code);
    return;
}

var order = result.Value;
```

Or use `TryGetValue` when you want to avoid the `IsFailure` branch:

```csharp
if (result.TryGetValue(out var order))
{
    // use order
}
```

### Composing results

`Map` and `Bind` let you build a pipeline where failures short-circuit automatically:

```csharp
// Map transforms the success value.
var summary = await service.GetAsync(id, ct)
    .Map(o => o.Total);

// Bind flattens another Result into the chain.
var receipt = await service.GetAsync(id, ct)
    .Bind(o => _payment.CreateReceiptAsync(o, ct));
```

Both propagate the original failure unchanged, so you never lose the error context.

### Errors are structured

```csharp
var error = Error.Create("validation.failed", "Email is invalid.")
    .WithMetadata("field", "email");

error.Code;              // "validation.failed"  — stable, machine-readable
error.Message;           // "Email is invalid."  — human-readable
error.Metadata?["field"]; // "email"             — structured context
```

### Multiple validation failures

```csharp
var errors = new[]
{
    Error.Create("field.required", "Name is required."),
    Error.Create("field.invalid", "Email is invalid."),
};

return Result<Order>.Failure(new ValidationError(errors).ToError());
```

---

## Guard

Guard clauses validate arguments at the boundary, failing fast with the **actual
parameter name** — no extra plumbing required.

```csharp
using SharpGuard;

public async Task<decimal> DiscountAsync(Order order, decimal rate)
{
    Guard.NotNull(order);
    Guard.NotNullOrWhiteSpace(order.CustomerId);
    Guard.GreaterThan(rate, 0m);
    Guard.InRange(rate, 0m, 1m);
    Guard.NotEmpty(order.Lines);

    // ...
}
```

```csharp
Guard.NotNull(order);
// throws ArgumentNullException with ParamName == "order"

Guard.NotNullOrWhiteSpace(name);
// throws ArgumentException with ParamName == "name"
```

The parameter name is captured automatically via `CallerArgumentExpression` — no string
literals to keep in sync.

---

## Design notes

- **`Result<T>` is a readonly struct.** No allocation on the happy path, and it cannot be
  accidentally set to `null`.
- **`Result` (non-generic)** exists for operations that only succeed or fail. `Unit` gives
  you a value to carry when you need to compose with `Result<T>`.
- **`Error` is a record**, so it compares by value — useful in tests and as a dictionary key.
- **Failures never throw.** `Value` throws only when you force it, and the message names the
  error code so the cause is obvious.

---

## API surface

| Type | Purpose |
|---|---|
| `Result<TValue>` | Success-or-failure with a value |
| `Result` | Success-or-failure without a value |
| `Error` | Structured failure description |
| `ValidationError` | Aggregate of multiple validation failures |
| `Unit` | Single-value success marker |
| `Guard` | Argument validation guard clauses |

---

## Building

```bash
dotnet build
dotnet test
```

The CI workflow builds and tests against .NET 8, 9 and 10.

---

## Contributing

Issues and pull requests are welcome. Please make sure:

1. `dotnet test` passes
2. New behaviour comes with tests
3. Public API changes are noted in `CHANGELOG.md`

---

## License

[MIT](LICENSE) © 2026 齐天大圣

---

<div align="center">

如果这个库对你有帮助，欢迎给个 ⭐ Star —— 这会让我持续投入更多 .NET 基础组件。

**Author** · [齐天大圣](https://github.com/lovinglovey) · C# / .NET 后端工程师

</div>
