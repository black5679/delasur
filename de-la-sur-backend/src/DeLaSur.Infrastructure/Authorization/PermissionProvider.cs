using DeLaSur.Application.Authorization;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Infrastructure.Authorization;

internal sealed class PermissionProvider(ApplicationDbContext context)
{
    public async Task<HashSet<string>> GetForUserIdAsync(int userId)
    {
        UserRole[] roles = await context.Users
            .Where(user => user.Id == userId)
            .SelectMany(user => user.Roles.Select(role => role.Role))
            .ToArrayAsync();

        var permissions = new HashSet<string>();
        if (roles.Contains(UserRole.Admin))
        {
            permissions.UnionWith(
            [
                PermissionCodes.UsersManage,
                PermissionCodes.PurchasingManage,
                PermissionCodes.ReceivingRegister,
                PermissionCodes.RawMaterialsManage,
                PermissionCodes.RawMaterialsRead,
                PermissionCodes.BillingIssue,
                PermissionCodes.SalesManage,
                PermissionCodes.PricingManage,
                PermissionCodes.SuppliersManage,
                PermissionCodes.VaultsManage,
                PermissionCodes.ProductsManage,
                PermissionCodes.ManufacturingManage,
                PermissionCodes.MasterDataManage,
                PermissionCodes.ComplaintsManage
            ]);
        }
        if (roles.Contains(UserRole.Operator))
        {
            permissions.UnionWith(
            [
                PermissionCodes.PurchasingManage,
                PermissionCodes.ReceivingRegister,
                PermissionCodes.RawMaterialsRead,
                PermissionCodes.SalesManage,
                PermissionCodes.SuppliersManage,
                PermissionCodes.VaultsManage,
                PermissionCodes.ProductsManage,
                PermissionCodes.ManufacturingManage,
                PermissionCodes.ComplaintsManage
            ]);
        }

        return permissions;
    }
}
