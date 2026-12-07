namespace DTOs.Role
{
    public class RoleGridDTO
    {
        /// <summary> The unique identifier of the Role.</summary>
        public int ID { get; set; }

        /// <summary> The name of the Role.</summary>
        public required string Name { get; set; }

        /// <summary> The name of the associated Dashboard Profile. </summary>

        public string DashboardProfileName { get; set; }
    }
}
