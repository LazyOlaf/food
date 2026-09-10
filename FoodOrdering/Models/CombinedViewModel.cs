namespace FoodOrdering.Models
{
    public class CombinedViewModel
    {
        public List<FoodOrdering.Models.Restaurants> Restaurants { get; set; } = [];
        public List<FoodOrdering.Models.MenuItems> MenuItems { get; set; } = [];
    }
}