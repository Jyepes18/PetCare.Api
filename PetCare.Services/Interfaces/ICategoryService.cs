using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface ICategoryService
{
    Task<Result<string, int>> InsertCategory(Category category, CancellationToken ct);
    Task<Result<IEnumerable<Category>, int>> GetCategories(bool? active, CancellationToken ct);
    Task<Result<Category, int>> GetCategory(int categoryId, CancellationToken ct);
    Task<Result<string, int>> UpdateCategory(int categoryId, Category category, CancellationToken ct);
    Task<Result<string, int>> DeleteCategory(int categoryId, CancellationToken ct);
    Task<Result<string, int>> DeactivateCategory(int categoryId, CancellationToken ct);
    Task<Result<string, int>> ActivateCategory(int categoryId, CancellationToken ct);
}
