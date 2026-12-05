using System.Collections.Generic;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

/// <summary>
/// B1 and B2 - the two LINQ searches over the catalogue.
/// </summary>
public sealed class PartBSearchTests
{
    [Fact]
    public void SearchByTitle_MatchesPartOfTheTitleIgnoringCase()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.Equal(new[] { 1 }, Ids(manager.SearchByTitle("curry")));
        Assert.Equal(new[] { 1 }, Ids(manager.SearchByTitle("CUR")));
        Assert.Equal(new[] { 2 }, Ids(manager.SearchByTitle("veg")));
    }

    [Fact]
    public void SearchByTitle_ReturnsEveryRecipeWhoseTitleContainsTheTerm()
    {
        var manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Beef Curry" },
            new Recipe { Id = 2, Title = "Chicken Curry" },
            new Recipe { Id = 3, Title = "Vegetable Soup" }
        });

        // Two titles match, and each of them is returned once.
        Assert.Equal(new[] { 1, 2 }, Ids(manager.SearchByTitle("curry")));
    }

    [Fact]
    public void SearchByTitle_IgnoresSpacesAroundTheSearchText()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        // Typing a term with stray spaces should behave like the trimmed term,
        // otherwise " curry " would silently match nothing.
        Assert.Equal(new[] { 1 }, Ids(manager.SearchByTitle("  curry  ")));
        Assert.Equal(new[] { 3 }, Ids(manager.SearchByIngredient("  bread ")));
    }

    [Fact]
    public void SearchByTitle_ReturnsEmptyWhenNothingMatches()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.Empty(manager.SearchByTitle("lasagne"));
    }

    [Fact]
    public void SearchByTitle_BlankSearchReturnsTheWholeCatalogue()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.Equal(3, manager.SearchByTitle(string.Empty).Count);
        Assert.Equal(3, manager.SearchByTitle("   ").Count);
    }

    [Fact]
    public void SearchByIngredient_MatchesAnyIngredientIgnoringCase()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.Equal(new[] { 2 }, Ids(manager.SearchByIngredient("carrot")));
        Assert.Equal(new[] { 2 }, Ids(manager.SearchByIngredient("CARROT")));
        Assert.Equal(new[] { 3 }, Ids(manager.SearchByIngredient("bread")));
    }

    [Fact]
    public void SearchByIngredient_ReturnsARecipeOnlyOnceWhenSeveralIngredientsMatch()
    {
        var manager = new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 7,
                Title = "Omelette",
                Ingredients = new List<string> { "2 eggs", "1 egg white", "10g butter" }
            }
        });

        Assert.Equal(new[] { 7 }, Ids(manager.SearchByIngredient("egg")));
    }

    [Fact]
    public void SearchByIngredient_ReturnsEmptyWhenNothingMatches()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        Assert.Empty(manager.SearchByIngredient("truffle"));
    }

    private static int[] Ids(IReadOnlyList<Recipe> recipes)
    {
        int[] ids = new int[recipes.Count];
        for (int index = 0; index < recipes.Count; index++)
        {
            ids[index] = recipes[index].Id;
        }

        return ids;
    }
}