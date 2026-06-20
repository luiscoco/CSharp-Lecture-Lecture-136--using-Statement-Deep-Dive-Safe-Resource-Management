# using Directive vs using Statement

The `using` keyword has more than one meaning in C#.

## 1. using directive

```csharp
using System.Text;
```

A using directive imports a namespace so you can refer to types without writing the full namespace every time.

## 2. using statement

```csharp
using (var resource = new FakeResource())
{
    resource.Use();
}
```

A using statement controls resource lifetime. It calls `Dispose` when execution leaves the block.

## 3. using declaration

```csharp
using var resource = new FakeResource();
resource.Use();
```

A using declaration also controls resource lifetime, but it disposes at the end of the current scope instead of at the end of a visible block.

## Beginner Rule

- Use `using System.Text;` to import namespaces.
- Use `using (...) { }` to create a small resource lifetime block.
- Use `using var` when the resource should live until the end of the current method or local scope.
