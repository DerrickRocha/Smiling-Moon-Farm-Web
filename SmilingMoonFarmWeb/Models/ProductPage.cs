using SmilingMoonFarmWeb.Entities;

namespace SmilingMoonFarmWeb.Models;

public record ProductPage(List<Product> Products, int Page, int PageSize, int TotalCount)
{
    public bool HasMore => Products.Count > 0 && (long)Page * PageSize < TotalCount;
}
