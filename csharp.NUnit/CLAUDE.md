# Gilded Rose Kata — csharp.NUnit

Gilded Rose refactoring kata, .NET/NUnit variant.

## Commands

Run all commands from `csharp.NUnit/`:

```bash
dotnet build
dotnet test
dotnet test --collect:"XPlat Code Coverage"
```

## Kata constraints

- Do not alter the `Item` class or its properties
- Do not alter the `GildedRose` class name
- `Sulfuras` quality is always 80 and never changes
- Quality never goes negative, never exceeds 50 (except Sulfuras)

## Test state

Approval tests removed. Extend `GildedRoseTests/GildedRoseTest.cs` when adding coverage.

Coverage baseline: 24.6% lines / 28.6% branches (1 test, 1 item type).
