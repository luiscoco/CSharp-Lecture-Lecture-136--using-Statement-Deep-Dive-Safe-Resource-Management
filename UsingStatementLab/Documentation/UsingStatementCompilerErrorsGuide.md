# Common using Compiler Errors Guide

## 1. Type does not implement IDisposable

Incorrect:

```csharp
using var text = "not disposable";
```

`using` requires a disposable type. A string does not implement `IDisposable`.

Correct:

```csharp
using var reader = new StreamReader(path);
```

## 2. Assigning a new value to a using variable

Incorrect:

```csharp
using var reader = new StreamReader(path);
reader = new StreamReader(otherPath);
```

A local declared with `using var` cannot be reassigned.

Correct:

```csharp
using var reader = new StreamReader(path);
using var otherReader = new StreamReader(otherPath);
```

## 3. Using a disposed object after a using block

Incorrect:

```csharp
StreamReader reader;
using (reader = new StreamReader(path))
{
    Console.WriteLine(reader.ReadLine());
}

Console.WriteLine(reader.ReadLine());
```

The reader has already been disposed.

Correct:

```csharp
using var reader = new StreamReader(path);
Console.WriteLine(reader.ReadLine());
```

## 4. Confusing using directive with using statement

Incorrect:

```csharp
using System.Text
{
    // This is not how namespace imports work.
}
```

Correct:

```csharp
using System.Text;
```

Use namespace imports at the top of a file. Use `using (...)` blocks for disposable objects.

## 5. await using with a type that is not async disposable

Incorrect:

```csharp
await using var resource = new StreamReader(path);
```

`await using` requires a type that implements `IAsyncDisposable`.

Correct:

```csharp
await using var resource = new AsyncResource();
```

## 6. Jumping over using declarations with goto

Incorrect:

```csharp
goto Skip;
using var reader = new StreamReader(path);
Skip:
Console.WriteLine("Skipped declaration.");
```

The compiler prevents invalid jumps that would skip lifetime setup for a using declaration.

Correct:

```csharp
if (File.Exists(path))
{
    using var reader = new StreamReader(path);
    Console.WriteLine(reader.ReadLine());
}
```

## Summary

Synchronous `using` requires a disposable type. `await using` requires an async disposable type. The compiler also protects the readonly nature and lifetime rules of using variables.
