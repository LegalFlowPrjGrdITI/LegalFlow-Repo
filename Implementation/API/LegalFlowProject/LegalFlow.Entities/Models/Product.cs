using LegalFlow.Entities.Commans;
using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models.Users;

namespace LegalFlow.Entities.Models;

public class Product : GeneralLocalizableEntity
{
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public double Rating { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public string CategoryId { get; set; }

    public Category? Category { get; set; }

    // RelationShip With Admin
    [ForeignKey(nameof(Admin))]
    [InverseProperty(nameof(Admin.Products))]
    public string AdminId { get; set; }
    public Admin Admin { get; set; } = null!;
}
