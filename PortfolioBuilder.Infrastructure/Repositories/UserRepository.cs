using Dapper;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Infrastructure.Data;
using PortfolioBuilder.Infrastructure.Interfaces;

namespace PortfolioBuilder.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _db;

        public UserRepository(IDbConnectionFactory db) => _db = db;

        public async Task<UserModel> GetByIdAsync(int userId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<UserModel>(
                "SELECT u.*, r.RoleName FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId WHERE u.UserId = @UserId",
                new { UserId = userId });
        }

        public async Task<UserModel> GetByUsernameAsync(string username)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<UserModel>(
                "EXEC sp_GetUserByUsername @Username", new { Username = username });
        }

        public async Task<UserModel> GetByEmailAsync(string email)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<UserModel>(
                "SELECT u.*, r.RoleName FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId WHERE u.Email = @Email AND u.IsActive = 1",
                new { Email = email });
        }

        public async Task<IEnumerable<UserModel>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<UserModel>(
                "SELECT u.*, r.RoleName FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId ORDER BY u.CreatedAt DESC");
        }

        public async Task<int> CreateAsync(UserModel user)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO Users (Username, Email, PasswordHash, PasswordSalt, RoleId, IsActive, CreatedBy)
                  VALUES (@Username, @Email, @PasswordHash, @PasswordSalt, @RoleId, @IsActive, @CreatedBy);
                  SELECT SCOPE_IDENTITY();", user);
        }

        public async Task<bool> UpdateAsync(UserModel user)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                @"UPDATE Users SET Username=@Username, Email=@Email, RoleId=@RoleId,
                  IsActive=@IsActive, UpdatedAt=GETDATE() WHERE UserId=@UserId", user);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int userId)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                "UPDATE Users SET IsActive=0, UpdatedAt=GETDATE() WHERE UserId=@UserId",
                new { UserId = userId });
            return rows > 0;
        }

        public async Task<bool> UpdateLastLoginAsync(int userId)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                "UPDATE Users SET LastLoginAt=GETDATE() WHERE UserId=@UserId",
                new { UserId = userId });
            return rows > 0;
        }
    }

    public class RoleRepository : IRoleRepository
    {
        private readonly IDbConnectionFactory _db;

        public RoleRepository(IDbConnectionFactory db) => _db = db;

        public async Task<RoleModel> GetByIdAsync(int roleId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<RoleModel>(
                "SELECT * FROM Roles WHERE RoleId = @RoleId", new { RoleId = roleId });
        }

        public async Task<IEnumerable<RoleModel>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<RoleModel>("SELECT * FROM Roles WHERE IsActive=1 ORDER BY RoleName");
        }

        public async Task<int> CreateAsync(RoleModel role)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                "INSERT INTO Roles (RoleName, Description, IsActive) VALUES (@RoleName, @Description, @IsActive); SELECT SCOPE_IDENTITY();", role);
        }

        public async Task<bool> UpdateAsync(RoleModel role)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                "UPDATE Roles SET RoleName=@RoleName, Description=@Description, UpdatedAt=GETDATE() WHERE RoleId=@RoleId", role);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int roleId)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                "UPDATE Roles SET IsActive=0 WHERE RoleId=@RoleId", new { RoleId = roleId });
            return rows > 0;
        }
    }

    public class MenuRepository : IMenuRepository
    {
        private readonly IDbConnectionFactory _db;

        public MenuRepository(IDbConnectionFactory db) => _db = db;

        public async Task<MenuModel> GetByIdAsync(int menuId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<MenuModel>(
                "SELECT * FROM Menus WHERE MenuId=@MenuId", new { MenuId = menuId });
        }

        public async Task<IEnumerable<MenuModel>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<MenuModel>("SELECT * FROM Menus WHERE IsActive=1 ORDER BY SortOrder");
        }

        public async Task<IEnumerable<MenuModel>> GetMenuTreeAsync()
        {
            using var conn = _db.CreateConnection();
            var allMenus = (await conn.QueryAsync<MenuModel>(
                "SELECT * FROM Menus WHERE IsActive=1 ORDER BY SortOrder")).ToList();

            var rootMenus = allMenus.Where(m => m.ParentMenuId == null).ToList();
            foreach (var menu in rootMenus)
                menu.Children = allMenus.Where(m => m.ParentMenuId == menu.MenuId).ToList();

            return rootMenus;
        }

        public async Task<IEnumerable<MenuModel>> GetMenusByRoleAsync(int roleId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<MenuModel>(
                @"SELECT m.* FROM Menus m
                  INNER JOIN Permissions p ON m.MenuId = p.MenuId
                  WHERE p.RoleId = @RoleId AND p.CanView = 1 AND m.IsActive = 1
                  ORDER BY m.SortOrder", new { RoleId = roleId });
        }

        public async Task<int> CreateAsync(MenuModel menu)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                "INSERT INTO Menus (MenuName, MenuUrl, Icon, ParentMenuId, SortOrder) VALUES (@MenuName, @MenuUrl, @Icon, @ParentMenuId, @SortOrder); SELECT SCOPE_IDENTITY();", menu);
        }

        public async Task<bool> UpdateAsync(MenuModel menu)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                "UPDATE Menus SET MenuName=@MenuName, MenuUrl=@MenuUrl, Icon=@Icon, ParentMenuId=@ParentMenuId, SortOrder=@SortOrder WHERE MenuId=@MenuId", menu);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int menuId)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                "UPDATE Menus SET IsActive=0 WHERE MenuId=@MenuId", new { MenuId = menuId });
            return rows > 0;
        }
    }

    public class PermissionRepository : IPermissionRepository
    {
        private readonly IDbConnectionFactory _db;

        public PermissionRepository(IDbConnectionFactory db) => _db = db;

        public async Task<IEnumerable<PermissionModel>> GetByRoleIdAsync(int roleId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<PermissionModel>(
                "EXEC sp_GetPermissionsByRole @RoleId", new { RoleId = roleId });
        }

        public async Task<PermissionModel> GetByRoleAndMenuAsync(int roleId, int menuId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<PermissionModel>(
                "SELECT * FROM Permissions WHERE RoleId=@RoleId AND MenuId=@MenuId",
                new { RoleId = roleId, MenuId = menuId });
        }

        public async Task<bool> HasPermissionAsync(int roleId, int menuId, string action)
        {
            using var conn = _db.CreateConnection();
            var col = action switch { "Create" => "CanCreate", "Edit" => "CanEdit", "Delete" => "CanDelete", _ => "CanView" };
            var result = await conn.ExecuteScalarAsync<int>(
                $"SELECT ISNULL({col},0) FROM Permissions WHERE RoleId=@RoleId AND MenuId=@MenuId",
                new { RoleId = roleId, MenuId = menuId });
            return result == 1;
        }

        public async Task<bool> SavePermissionsAsync(int roleId, List<PermissionModel> permissions)
        {
            using var conn = _db.CreateConnection();
            using var tran = conn.BeginTransaction();
            try
            {
                await conn.ExecuteAsync("DELETE FROM Permissions WHERE RoleId=@RoleId", new { RoleId = roleId }, tran);
                foreach (var p in permissions)
                {
                    p.RoleId = roleId;
                    await conn.ExecuteAsync(
                        "INSERT INTO Permissions (RoleId, MenuId, CanView, CanCreate, CanEdit, CanDelete) VALUES (@RoleId, @MenuId, @CanView, @CanCreate, @CanEdit, @CanDelete)",
                        p, tran);
                }
                tran.Commit();
                return true;
            }
            catch { tran.Rollback(); return false; }
        }

        public async Task<bool> DeleteByRoleIdAsync(int roleId)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync("DELETE FROM Permissions WHERE RoleId=@RoleId", new { RoleId = roleId });
            return true;
        }
    }
}
