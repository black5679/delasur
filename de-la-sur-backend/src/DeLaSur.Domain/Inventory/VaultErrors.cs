using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Inventory;

public static class VaultErrors
{
    public static Error NotFound(int id) => Error.NotFound("Vaults.NotFound", $"Vault '{id}' was not found.");
    public static Error TypeNotFound(int id) => Error.NotFound("Vaults.TypeNotFound", $"Vault type '{id}' was not found.");
    public static Error DuplicateName => Error.Conflict("Vaults.DuplicateName", "A vault with this name already exists.");
    public static Error HasStock(int id) => Error.Conflict("Vaults.HasStock", $"Vault '{id}' has inventory history and cannot be deleted. Mark it inactive instead.");
}
