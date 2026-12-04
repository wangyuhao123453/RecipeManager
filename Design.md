# Design

Part B design notes, answering the three questions in the Part B specification.

## 1. Saved recipe collection

For the saved/favourite feature I chose a `HashSet<int>` of recipe IDs.

- **Add** — `Add` inserts in average constant time and returns `false` when the ID
  is already present, so duplicate prevention is built in rather than something I
  have to check with a separate lookup.
- **Remove** — `Remove` also works in average constant time and reports whether the
  ID was actually there.
- **Membership checks** — `Contains` is a hash lookup, so answering "is this recipe
  saved?" does not depend on how many recipes are saved.
- **Why a set suits this feature** — the feature only needs to know whether a given
  recipe ID is saved. There is no ordering to maintain and no positional access, so a
  set fits better than a list. A `List<int>` would need a linear scan both to prevent
  duplicates and to answer `Contains`, and a `Dictionary<int, bool>` would store a
  value that carries no information.

Only IDs that already exist in the catalogue are accepted, so the set can never hold
an unknown recipe.

## 2. Integration

Part B extends the existing `RecipeManager` rather than adding a parallel system. The
two searches and the protein report are LINQ queries over the same
`Dictionary<int, Recipe>` catalogue that Part A already maintains, so they see exactly
the recipes that `AddRecipe` and `RemoveRecipe` have produced, and they rely on the
supplied `Nutrition.ProteinG` property for the report. The saved collection is one more
private field on the same class, exposed through methods on the same `IRecipeManager`
implementation, which is why the supplied console menu can call it without any new
plumbing. Nothing in the Part A collections changed: the cooking plan, shopping list,
removed-recipe stack and instruction queue keep the behaviour and the tests they had
before.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title/ingredient search | Recipe collection | O(n) | Each recipe may need to be inspected. |
| Check whether a recipe is saved | HashSet | Average O(1) | Membership is a hash lookup on the ID, so no scan of the saved IDs is needed. |