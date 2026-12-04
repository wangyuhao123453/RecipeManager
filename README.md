# Recipe Management System — Student Starter

GitHub repository: https://github.com/wangyuhao123453/RecipeManager

Starter repository for Parts A and B. Implement `RecipeManager` in Core; the Application menu and JSON loader are supplied.

## What is supplied

- `RecipeManagement.Core/Models/` — recipe model classes
- `RecipeManagement.Core/RecipeLoader.cs` — reads `data/recipes.json`
- `RecipeManagement.Core/IRecipeManager.cs` — public API
- `RecipeManagement.Application/` — console menu (options labelled PartA / PartB)
- `RecipeManagement.Tests/` — example tests
- `data/recipes.json` — recipe dataset

## What you implement

**Part A** — `RecipeManager.cs` using:

- `Dictionary<int, Recipe>`
- `List<string>`
- `LinkedList<int>`
- `Stack<int>`
- `Queue<string>`

**Part B** — LINQ searches, protein report, saved-recipe collection, `Design.md`, and more tests.

## Build and run

Open `StudentPackage/RecipeManagement.sln`:

```bash
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

Part A status: `dotnet test` passes all 52 unit tests covering the catalogue,
shopping list, cooking plan, removed-recipe history and instruction queue.

Part B status: the two LINQ searches, the highest-protein report and the saved
recipe collection are implemented on top of the Part A code, with the design notes
in `Design.md`. `dotnet test` passes all 71 unit tests (52 from Part A, 19 from
Part B).

Until you implement `RecipeManager`, menu options print a **Not implemented** message.

## AI acknowledgement

AI acknowledgement: I used Doubao in both Part A and Part B. In Part A it helped me
understand C# collection classes (Dictionary, List, LinkedList, Stack and Queue), how
to write xUnit tests, and how to interpret build and test errors. In Part B it helped
me understand LINQ queries (`Where`, `Any`, `OrderByDescending`, `Take`), how to choose
a standard collection for the saved-recipe feature (I chose `HashSet<int>` and explain
why in `Design.md`), and how to reason about the expected costs of each operation.
I reviewed the resulting code, can explain every method in the submitted solution, and
take responsibility for it. I based the submitted solution on my own understanding of
the course material.
