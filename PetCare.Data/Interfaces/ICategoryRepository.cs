using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface ICategoryRepository
{
    Task<int> InsertCategory(CategoryEntity categoryEntity, CancellationToken ct);
    Task<IEnumerable<CategoryEntity>> GetCategories(bool? active, CancellationToken ct);
    Task<CategoryEntity?> GetCategory(int categoryId, CancellationToken ct);
    Task<int> UpdateCategory(CategoryEntity categoryEntity, CancellationToken ct);
    Task<int> DeleteCategory(int categoryId, CancellationToken ct);
    Task<int> DeactivateCategory(int categoryId, CancellationToken ct);
    Task<int> ActivateCategory(int categoryId, CancellationToken ct);
    Task<bool> ExistsCategoryByName(string name, int? categoryId, CancellationToken ct);
    Task<bool> HasProviders(int categoryId, bool? active, CancellationToken ct);
}
