using System.ComponentModel.DataAnnotations;

namespace MarcasBlancasWeb.Models;

public class Product
{
    [Required(ErrorMessage = "Ingrese el nombre del producto.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione la subdivisión comercial.")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "Precio de marca tradicional")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Ingrese un precio válido mayor que cero.")]
    public decimal TraditionalPrice { get; set; }

    [Display(Name = "Precio de la marca blanca")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Ingrese un precio válido mayor que cero.")]
    public decimal WhiteBrandPrice { get; set; }

    [Display(Name = "Ahorro")]
    public decimal SavingsAmount => Math.Max(TraditionalPrice - WhiteBrandPrice, 0m);

    [Display(Name = "% de ahorro")]
    public decimal SavingsPercentage => TraditionalPrice > 0m
        ? Math.Round(SavingsAmount / TraditionalPrice * 100m, 2)
        : 0m;
}

public class ProductViewModel
{
    public Product Product { get; set; } = new();
    public List<Product> Products { get; set; } = new();
}
