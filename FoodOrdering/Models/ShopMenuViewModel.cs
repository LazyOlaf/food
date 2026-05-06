namespace FoodOrdering.Models
{
    public class ShopMenuViewModel
    {
        public List<FoodOrdering.Models.Restaurants> Restaurants { get; set; } = [];
        public List<FoodOrdering.Models.MenuItems> MenuItems { get; set; } = [];
    }
}