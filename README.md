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
in `Design.md`. `dotnet test` passes all 73 unit tests (52 from Part A, 21 from
Part B).

The Part B tests are grouped by requirement: `PartBSearchTests` covers B1 and B2,
`PartBProteinReportTests` covers B3 and `PartBSavedRecipeTests` covers B4 and B5.
Besides the happy paths they pin the awkward cases: a blank search term returns the
whole catalogue, a recipe that matches several ingredients is listed once, recipes
without protein data are left out of the report instead of breaking it, ties in the
report are ordered by recipe ID so the output is stable, and a search term typed
with stray spaces is treated as the trimmed term. `PartBSavedRecipeTests` also runs
one short end-to-end flow that uses a search, the report and the saved collection
without disturbing the Part A plan, shopping list or instruction queue.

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
