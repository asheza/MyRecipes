namespace MyRecipes.Models
{
  
    public class Recipe
    {
        public string Title { get; set; } = "";
        public string Category { get; set; } = "";
        public string PrepTime { get; set; } = "";
        public string Description { get; set; } = "";

      
        public string Ingredients { get; set; } = "";
        public string Instructions { get; set; } = "";

       
        public string Image { get; set; } = "";
    }
}
