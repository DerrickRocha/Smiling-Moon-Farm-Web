namespace SmilingMoonFarmWeb.Entities;

public record Product(int Id, List<Image> Images, int Price, string Name);