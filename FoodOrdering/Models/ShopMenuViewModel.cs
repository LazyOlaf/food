namespace FoodOrdering.Models
{
    public class ShopMenuViewModel
    {
        public int ShopId { get; set; }
        public List<MenuItems> MenuItems { get; set; } = [];
    }
}