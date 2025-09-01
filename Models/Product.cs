using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Product
{
    public int Id { get; set; }

    [Required]
    public string? Name { get; set; }
    public string? ProtectedPrice { get; set; }


    // store protected price string in DB

    // non-mapped property for UI handling
    [NotMapped]
    [Display(Name = "Price")]
    public decimal Price { get; set; }
}
