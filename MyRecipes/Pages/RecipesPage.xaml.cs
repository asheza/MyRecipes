using MyRecipes.Models;

namespace MyRecipes.Pages;

public partial class RecipesPage : ContentPage
{
    public List<Recipe> Recipes { get; set; }

    public RecipesPage()
    {
        InitializeComponent();

        Recipes = new List<Recipe>
        {
            new Recipe
            {
                Title="Fluffy Pancakes",
                Category="Breakfast",
                PrepTime="20 minutes",
                Description="Light and airy pancakes.",
                Ingredients="- Flour\n- Milk\n- Eggs\n- Sugar",
                Instructions="1. Mix ingredients\n2. Cook on skillet",
                Image="pancakes.jpg"
            },
            new Recipe
            {
                Title="Chicken Alfredo",
                Category="Italian",
                PrepTime="30 minutes",
                Description="Creamy pasta dish.",
                Ingredients="- Pasta\n- Chicken\n- Cream\n- Parmesan",
                Instructions="Cook pasta and mix with sauce.",
                Image="alfredo.jpg"
            },
            new Recipe
            {
                Title="Garden Salad",
                Category="Healthy",
                PrepTime="10 minutes",
                Description="Fresh vegetables and vinaigrette.",
                Ingredients="- Lettuce\n- Tomato\n- Cucumber",
                Instructions="Chop and toss.",
                Image="salad.jpg"
            },
            new Recipe
            {
                Title="Chocolate Cookies",
                Category="Dessert",
                PrepTime="25 minutes",
                Description="Soft chocolate chip cookies.",
                Ingredients="- Flour\n- Butter\n- Chocolate chips",
                Instructions="Bake at 350°F for 10 minutes.",
                Image="cookies.jpg"
            },
            new Recipe
            {
                Title="Tacos",
                Category="Mexican",
                PrepTime="20 minutes",
                Description="Quick weeknight tacos.",
                Ingredients="- Tortillas\n- Beef\n- Cheese",
                Instructions="Cook meat and assemble.",
                Image="tacos.jpg"
            }
        };

        BindingContext = this;
    }

    private async void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var recipe = (Recipe)e.CurrentSelection[0];

        await Navigation.PushAsync(new RecipeDetailsPage(recipe));

        ((CollectionView)sender).SelectedItem = null;
    }
}