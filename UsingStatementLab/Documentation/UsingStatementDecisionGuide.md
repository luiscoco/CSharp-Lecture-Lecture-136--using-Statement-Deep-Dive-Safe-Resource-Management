# using Statement Decision Guide

This guide helps you choose how to manage resource lifetimes in professional C# code.

## Decision Table

| Scenario | Recommended construct | Reason | Example |
| --- | --- | --- | --- |
| Small local resource lifetime | `using` statement | The block makes the lifetime obvious | `using (var reader = new StreamReader(path)) { ... }` |
| Resource should live to end of method | `using` declaration | Reduces unnecessary nesting | `using var writer = new StreamWriter(path);` |
| Need to understand generated cleanup | `try/finally` | Shows the mechanics behind `using` | `finally { resource?.Dispose(); }` |
| Async cleanup is required | `await using` | Calls and awaits `DisposeAsync` | `await using var resource = new AsyncResource();` |
| Class owns disposable fields | `IDisposable` | The class must release what it owns | `_timer.Dispose();` |
| Wrapper should not close caller stream | `leaveOpen: true` | Caller owns the underlying stream | `new StreamWriter(stream, leaveOpen: true)` |
| Service is injected by DI | No manual `using` | The container owns it | Constructor-injected service |

## 1. What the using statement does

The using statement calls `Dispose` when execution leaves the block. It is exception-safe because cleanup happens in a finally-like structure.

## 2. What the using declaration does

The using declaration calls `Dispose` at the end of the current scope.

## 3. When to use using statement

Use it when a short block makes the lifetime clearer.

## 4. When to use using declaration

Use it when the resource naturally lives until the end of the method or local scope.

## 5. When manual try/finally is useful

Use it mainly for learning or for unusual cleanup logic. Normal disposable consumption should use `using`.

## 6. When to use await using

Use `await using` for types that implement `IAsyncDisposable` and need asynchronous cleanup.

## 7. How IDisposable works

`IDisposable.Dispose` performs deterministic cleanup. It should be safe to call more than once.

## 8. How IAsyncDisposable works

`IAsyncDisposable.DisposeAsync` returns `ValueTask` and can await asynchronous cleanup.

## 9. Resource ownership rules

Dispose what you create and own. Do not dispose caller-owned or injected resources unless the contract transfers ownership.

## 10. Disposal order

Multiple using declarations are disposed in reverse order of creation.

## 11. Exception safety

If code inside a using block throws, `Dispose` still runs. The exception still propagates unless caught.

## 12. Common mistakes

- Using `using` with a non-disposable type.
- Returning a disposed stream.
- Disposing injected services.
- Blocking on `DisposeAsync`.
- Confusing using directives with using statements.

## 13. Practical professional rules

- Prefer `using` for files, streams, timers, and other disposable resources.
- Keep ownership explicit.
- Avoid broad lifetimes for resources that should be short-lived.
- Keep examples simple, but use proven libraries for complex parsing in real projects.
