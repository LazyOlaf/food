using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace FoodOrdering.Models
{
    public class Restaurants
    {
        [Key]
        public int Id { get; set;  }
        public int ShopId { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string service { get; set; } = string.Empty;
        public string cuisine { get; set; } = string.Empty;
    }
}
