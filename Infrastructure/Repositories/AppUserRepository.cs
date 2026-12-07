using Application.Modules.AppUser.Queries;
using Dapper;
using DTOs.AppUser;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Microsoft.AspNetCore.Identity;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories;

public class AppUserRepository(DbContext context, IPasswordHasher<AppUserModel> passwordHasher) : IAppUser
{
    #region MEMBER VARIABLES
    private readonly DbContext _context = context;
    private readonly IPasswordHasher<AppUserModel> _passwordHasher = passwordHasher;
    #endregion

    #region GET

    public async Task<IEnumerable<AppUserModel>> GetAllAppUser()
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<AppUserModel>(AppUserSqlQueries.GetNonAdminUsers);
    }

    public async Task<IEnumerable<AppUserDTO>> GetAppUserByRoleId(int roleId)
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<AppUserDTO>(AppUserSqlQueries.GetNonAdminUsersByRole, new { RoleId = roleId });
    }

    public async Task<IEnumerable<AppUserDTO>> GetUsersForRole(int roleId)
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<AppUserDTO>(AppUserSqlQueries.GetNonAdminUsersExcludingRole, new { roleId });
    }

    public async Task<int> AssignUsersToRole(AssignUsersRequest Model)
    {
        using var connection = _context.CreateConnection();
        return await connection.ExecuteAsync(AppUserSqlQueries.UpdateUsersRole, new { Model.RoleId, Model.UserIds });
    }

    public async Task<AppUserDTO> GetAppUserById(int id)
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AppUserDTO>(AppUserSqlQueries.GetUserByIdExcludingAdmin, new { id }) ??
       throw new KeyNotFoundException($"User with ID {id} not found.");
    }

    public async Task<Response> GetPagedListAsync(Request request)
    {
        var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = "(FirstName + ' ' + LastName)"
        };
        string sql = GridQueryBuilder.BuildGetAllQuery(request, AppUserSqlQueries.BaseQuery, AppUserSqlQueries.CountQuery, fieldMappings: fieldMappings);
        using var connection = _context.CreateConnection();
        using var multi = await connection.QueryMultipleAsync(sql, request);
        var data = await multi.ReadAsync<AppUserDTO>();
        var total = await multi.ReadSingleAsync<int>();
        return new Response(data.ToList(), [], total, false);
    }

    public async Task<AppUserModel?> GetUserByEmail(string email)
    {
        using var connection = _context.CreateConnection();
        var user = await connection.QueryFirstOrDefaultAsync<AppUserModel>(AppUserSqlQueries.GetUserByEmail, new { Email = email });
        return user;
    }

    public async Task<int> GetUserByEmailForUpdate(string email, int UserId)
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<int>(AppUserSqlQueries.GetUserByEmailExcludingSameUser, new { Email = email, UserId });
    }

    #endregion GET

    #region POST & PUT

    public async Task<AppUserModel> CreateAppUser(AppUserModel appUser)
    {
        appUser.Password = _passwordHasher.HashPassword(appUser, appUser.Password ?? string.Empty);
        using var connection = _context.CreateConnection();        
        return await connection.QuerySingleAsync<AppUserModel>(AppUserSqlQueries.InsertAppUser,appUser);
    }

    public async Task<bool> UpdateAppUser(AppUserModel appUser)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.ExecuteAsync(AppUserSqlQueries.UpdateUser, appUser);

        // When Users status updated to InActive Users must Logged Out
        if (result > 0 && !appUser.IsActive)
        {
            await connection.ExecuteAsync(AppUserSqlQueries.DeleteUserToken, new { appUser.ID });
            await connection.ExecuteAsync(AppUserSqlQueries.DeleteUserSessions, new { appUser.ID });
        }

        return result > 0;
    }

    #endregion POST & PUT

    #region DELETE

    public async Task<bool> DeleteAppUser(int id)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.ExecuteAsync(AppUserSqlQueries.DeleteUserWithHistory, new { id });
        return result > 0;
    }

    #endregion DELETE
}