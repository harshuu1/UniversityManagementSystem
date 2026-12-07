namespace DTOs.DynamicMenu
{
    public class RedirectPermissionDTO
    {
        // Indicates whether the user has permission to access the form
        // true  = permission granted
        // false = permission denied
        // null  = permission not evaluated / not applicable
        public bool? IsPermission { get; set; }

        // Path of the form or page to redirect the user to
        // Example: "Employee/EmployeeMasterFormList"
        public string? FormPath { get; set; }
    }
}
