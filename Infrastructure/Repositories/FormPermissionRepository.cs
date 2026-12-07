using Application.Modules.FormPermission.Queries;
using Dapper;
using DTOs.FormPermission;
using Entities.Models.FormPermission;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class FormPermissionRepository(DbContext context) : IFormPermission
    {

        #region Constructor

        private readonly DbContext _context = context;

        #endregion

        #region GET Methods

        public async Task<List<FormPermissionDto>> GetById(int RoleId)
        {
            using var connection = _context.CreateConnection();
            var record = await connection.QueryAsync<FormPermissionDto>(
                FormPermissionSQLQuery.GetByRoleId,
                new { RoleId });
            return record.ToList();
        }

        public async Task<List<FormPermissionModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            var records = await connection.QueryAsync<FormPermissionModel>(
                FormPermissionSQLQuery.GetAll);
            return records.ToList();
        }

        public async Task<List<FormPermissionModel>> GetAllForm()
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<FormPermissionModel>(
                FormPermissionSQLQuery.GetAllForms);
            return result.ToList();
        }

        public async Task<FormPermissionModel?> GetByRoleAndForm(int roleId, int formId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<FormPermissionModel>(
                FormPermissionSQLQuery.GetByRoleAndForm,
                new { RoleId = roleId, FormId = formId });
        }

        public async Task<List<int>> GetChildFormIds(int formId)
        {
            using var connection = _context.CreateConnection();
            var childFormIds = await connection.QueryAsync<int>(
                FormPermissionSQLQuery.GetChildFormIds,
                new { FormId = formId });
            return childFormIds.ToList();
        }

        #endregion

        #region CHECK Methods

        public async Task<bool> CheckFormExists(int formId)
        {
            using var connection = _context.CreateConnection();
            int formExists = await connection.ExecuteScalarAsync<int>(
                FormPermissionSQLQuery.CheckFormExists,
                new { formId });
            return formExists > 0;
        }

        public async Task<bool> CheckPermissionExists(int formId, int roleId)
        {
            using var connection = _context.CreateConnection();
            int count = await connection.ExecuteScalarAsync<int>(
                FormPermissionSQLQuery.CheckPermissionExists,
                new { formId, roleId });
            return count > 0;
        }

        public async Task<bool> CheckPermissionExistsForDelete(int formId, int roleId)
        {
            using var connection = _context.CreateConnection();
            var permission = await connection.QueryFirstOrDefaultAsync(
                FormPermissionSQLQuery.CheckPermissionExistsForDelete,
                new { FormId = formId, RoleId = roleId });
            return permission != null;
        }


        public async Task ValidatePermission(FormPermissionDto permission, bool isUpdate)
        {
            if (permission == null)
                throw new ApplicationException("Permission is required.");

            if (permission.FormId <= 0)
                throw new ApplicationException("FormId is required.");

            if (permission.RoleId <= 0)
                throw new ApplicationException("RoleId is required.");

            if (isUpdate && (permission.ID == null || permission.ID <= 0))
                throw new ApplicationException("Invalid Permission ID.");

            // Check Form Exist
            bool formExists = await CheckFormExists(permission.FormId);
            if (!formExists)
                throw new ApplicationException($"FormId {permission.FormId} does not exist.");

            // Check Permission Exist
            var existingPermission = await GetByRoleAndForm(permission.RoleId, permission.FormId);

            if (existingPermission != null)
            {
                if (isUpdate && existingPermission.ID != permission.ID)
                    throw new ApplicationException("Permission already exists for this form and role.");

                if (!isUpdate)
                    throw new ApplicationException("Permission already exists for this form and role.");
            }

         
            if (permission.IsEdit && permission.IsView)
                throw new ApplicationException("No need for view permission if edit permission is selected.");

            if (permission.IsDelete && permission.IsView)
                throw new ApplicationException("No need for view permission if delete permission is selected.");

            if (permission.IsEdit && permission.IsDelete && permission.IsView)
                throw new ApplicationException("Edit, Delete, and View cannot all be true at the same time.");
        }


        #endregion

        #region CRUD Methods

        public async Task<int> Create(FormPermissionModel permission)
        {
            using var connection = _context.CreateConnection();

            //permission.CREATEDBY = _userInfo.UserId;
            //permission.CREATEDDATE = DateTime.UtcNow;

            // Create query RETURNS SCOPE_IDENTITY(), so ExecuteScalarAsync MUST be used
            return await connection.ExecuteScalarAsync<int>(
                FormPermissionSQLQuery.Create,
                permission);
        }

        public async Task<int> Update(FormPermissionModel permission)
        {
            using var connection = _context.CreateConnection();

            //permission.MODIFIEDBY = _userInfo.UserId;
            //permission.MODIFIEDDATE = DateTime.UtcNow;

            // Update does NOT return identity, so ExecuteAsync is correct
            return await connection.ExecuteAsync(
                FormPermissionSQLQuery.Update,
                permission);
        }


        public async Task<int> Delete(int formId, int roleId, List<int> childFormIds)
        {
            using var connection = _context.CreateConnection();
            return await connection.ExecuteAsync(
                FormPermissionSQLQuery.Delete,
                new { FormId = formId, RoleId = roleId, ChildFormIds = childFormIds });
        }


        #endregion

    }
}
