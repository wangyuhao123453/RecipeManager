using System.Collections.Generic;
using System.Linq;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

/// <summary>
/// B4 and B5 - the saved recipe collection and its integration with Part A.
/// </summary>
public sealed class PartBSavedRecipeTests
{
    [Fact]
    public void AddSavedRecipe_SavesAnExistingRecipe()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.False(manager.IsRecipeSaved(1));
        Assert.True(manager.AddSavedRecipe(1));

        Assert.True(manager.IsRecipeSaved(1));
        Assert.Equal(new[] { 1 }, manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_RejectsARecipeThatIsNotInTheCatalogue()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.False(manager.AddSavedRecipe(99));
        Assert.False(manager.IsRecipeSaved(99));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_RejectsADuplicate()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.True(manager.AddSavedRecipe(2));
        Assert.False(manager.AddSavedRecipe(2));

        Assert.Single(manager.GetSavedRecipes());
    }

    [Fact]
    public void RemoveSavedRecipe_RemovesASavedRecipe()
    {
        RecipeManager manager = TestRecipes.CreateManager();
        manager.AddSavedRecipe(3);

        Assert.True(manager.RemoveSavedRecipe(3));
        Assert.False(manager.IsRecipeSaved(3));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void RemoveSavedRecipe_ReturnsFalseWhenTheRecipeWasNotSaved()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.False(manager.RemoveSavedRecipe(1));
    }

    [Fact]
    public void GetSavedRecipes_ContainsEverySavedId()
    {
        RecipeManager manager = TestRecipes.CreateManager();
        manager.AddSavedRecipe(3);
        manager.AddSavedRecipe(1);

        // The order of the saved IDs is not assessed, so compare as a set.
        Assert.Equal(new[] { 1, 3 }, manager.GetSavedRecipes().OrderBy(id => id));
    }

    [Fact]
    public void PartBFeatures_WorkAlongsideThePartACollections()
    {
        // Build the catalogue, then use a search, the protein report and the saved
        // collection without disturbing the Part A plan, shopping list or queue.
        var manager = new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 21,
                Title = "Chicken Curry",
                Ingredients = new List<string> { "500g chicken", "2 tbsp curry paste" },
                Instructions = new List<string> { "Brown the chicken", "Simmer" },
                Nutrition = new NutritionInfo { ProteinG = 38.0 }
            },
            new Recipe
            {
                Id = 22,
                Title = "Vegetable Curry",
                Ingredients = new List<string> { "1 onion", "2 carrots" },
                Instructions = new List<string> { "Chop", "Boil" },
                Nutrition = new NutritionInfo { ProteinG = 9.5 }
            }
        });

        IReadOnlyList<Recipe> curryMatches = manager.SearchByTitle("curry");
        Assert.Equal(2, curryMatches.Count);

        Recipe highest = manager.GetHighestProteinRecipes(1)[0];
        Assert.Equal(21, highest.Id);

        Assert.True(manager.AddSavedRecipe(highest.Id));
        Assert.True(manager.IsRecipeSaved(21));

        // Part A still behaves as before.
        Assert.True(manager.AddRecipeToCookingPlan(21));
        Assert.Equal(2, manager.AddIngredientsToShoppingList(21));
        Assert.True(manager.StartCooking(21));
        Assert.Equal("Brown the chicken", manager.PeekNextInstruction());

        Assert.True(manager.RemoveSavedRecipe(21));
        Assert.False(manager.IsRecipeSaved(21));
        Assert.Empty(manager.GetSavedRecipes());

        // Removing from the saved collection leaves the plan and queue untouched.
        Assert.Equal(new[] { 21 }, manager.GetCookingPlan());
        Assert.Equal(2, manager.PendingInstructionCount);
    }
}