using System.Collections.Generic;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

/// <summary>
/// B3 - the highest-protein report.
/// </summary>
public sealed class PartBProteinReportTests
{
    [Fact]
    public void GetHighestProteinRecipes_ReturnsTheRequestedNumberInDescendingOrder()
    {
        RecipeManager manager = CreateManagerWithProtein();

        IReadOnlyList<Recipe> top = manager.GetHighestProteinRecipes(2);

        Assert.Equal(new[] { 11, 12 }, Ids(top));
    }

    [Fact]
    public void GetHighestProteinRecipes_ReturnsFewerWhenTheCatalogueIsSmallerThanTheRequest()
    {
        RecipeManager manager = CreateManagerWithProtein();

        // Only three recipes carry protein data, so asking for ten gives three.
        Assert.Equal(3, manager.GetHighestProteinRecipes(10).Count);
    }

    [Fact]
    public void GetHighestProteinRecipes_ExcludesRecipesWithoutNutritionData()
    {
        RecipeManager manager = CreateManagerWithProtein();

        // Recipe 14 has no Nutrition object and recipe 15 has one without a
        // protein value; neither can be ranked, so neither may appear.
        IReadOnlyList<Recipe> all = manager.GetHighestProteinRecipes(10);

        Assert.DoesNotContain(all, recipe => recipe.Id == 14);
        Assert.DoesNotContain(all, recipe => recipe.Id == 15);
        Assert.Equal(3, all.Count);
    }

    [Fact]
    public void GetHighestProteinRecipes_BreaksATieByRecipeId()
    {
        // Two recipes carry the same protein value. The report must still come out
        // in a stable order, so the lower ID is listed first.
        var manager = new RecipeManager(new[]
        {
            WithProtein(42, "Late entry", 20.0),
            WithProtein(41, "Early entry", 20.0)
        });

        Assert.Equal(new[] { 41, 42 }, Ids(manager.GetHighestProteinRecipes(2)));
    }

    [Fact]
    public void GetHighestProteinRecipes_ZeroOrNegativeCountReturnsEmpty()
    {
        RecipeManager manager = CreateManagerWithProtein();

        Assert.Empty(manager.GetHighestProteinRecipes(0));
        Assert.Empty(manager.GetHighestProteinRecipes(-5));
    }

    [Fact]
    public void GetHighestProteinRecipes_ReturnsEmptyWhenNoRecipeHasProteinData()
    {
        RecipeManager manager = TestRecipes.CreateManager();

        // The test recipes carry no nutrition information at all; the report must
        // cope with that instead of throwing.
        Assert.Empty(manager.GetHighestProteinRecipes(3));
    }

    private static RecipeManager CreateManagerWithProtein() => new(new[]
    {
        WithProtein(11, "Steak", 45.0),
        WithProtein(12, "Lentil Bake", 32.5),
        WithProtein(13, "Green Salad", 4.0),
        new Recipe { Id = 14, Title = "Toast" },
        new Recipe
        {
            Id = 15,
            Title = "Mystery Broth",
            Nutrition = new NutritionInfo { ProteinG = null }
        }
    });

    private static Recipe WithProtein(int id, string title, double protein) => new()
    {
        Id = id,
        Title = title,
        Nutrition = new NutritionInfo { ProteinG = protein }
    };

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