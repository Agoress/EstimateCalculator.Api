using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public class MaterialService : IMaterialService
{
    private static readonly List<Material> Materials = new()
    {
        new Material { Id = 1, Name = "Плитка керамическая", Unit = "м²", BasePrice = 850.00m, Category = "tiling" },
        new Material { Id = 2, Name = "Краска водоэмульсионная", Unit = "л", BasePrice = 420.00m, Category = "painting" },
        new Material { Id = 3, Name = "Ламинат", Unit = "м²", BasePrice = 1100.00m, Category = "flooring" },
        new Material { Id = 4, Name = "Клей плиточный", Unit = "кг", BasePrice = 180.00m, Category = "tiling" }
    };

    public IEnumerable<Material> GetAll(string? category = null)
    {
        if (string.IsNullOrWhiteSpace(category))
            return Materials;
        return Materials.Where(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }

    public Material? GetById(int id) => Materials.FirstOrDefault(m => m.Id == id);
}