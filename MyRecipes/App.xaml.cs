using MyRecipes.Pages;

namespace MyRecipes;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new RecipesPage());
    }
}