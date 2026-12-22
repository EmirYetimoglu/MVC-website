using System.ComponentModel.DataAnnotations;

namespace MvcWebsite.Models;

public class InventoryItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    [Display(Name = "Product")]
    public string Name { get; set; } = "";

    [Required]
    [StringLength(10)]
    [Display(Name = "Item code")]
    public string ItemCode { get; set; } = "";

    [Required]
    [StringLength(40)]
    public string Category { get; set; } = "";

    [Range(typeof(decimal), "0", "1000000")]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    [Display(Name = "In stock")]
    public int Stock { get; set; }
}

public class InventoryIndexViewModel
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string Sort { get; set; } = "name";
    public bool InStockOnly { get; set; }

    public List<string> Categories { get; set; } = new();
    public List<InventoryItem> Items { get; set; } = new();

    public int TotalUnits => Items.Sum(i => i.Stock);
    public decimal StockValue => Items.Sum(i => i.Price * i.Stock);
}
