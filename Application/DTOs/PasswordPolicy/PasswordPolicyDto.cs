using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.PasswordPolicy
{
    public class PasswordPolicyDto
    {
        /// <summary>///The unique id of the password policy./// </summary>
        public int ID { get; set; }
        /// <summary>/// Duration before the password expires and needs to be changed./// </summary>
        public int Duration { get; set; }
        /// <summary>/// Minimum length required for a password./// </summary>
        public int MinLength { get; set; }
        /// <summary>/// Maximum length allowed for a password./// </summary>
        public int MaxLength { get; set; }
        /// <summary>/// Boolean flag indicating whether a password must contain at least one number./// </summary>
        public bool Number { get; set; }
        /// <summary>/// Boolean flag indicating whether a password must contain at least one uppercase letter./// </summary>
        public bool UpperCase { get; set; }
        /// <summary>/// Boolean flag indicating whether a password must contain at least one lowercase letter./// </summary>
        public bool LowerCase { get; set; }
        /// <summary>/// Boolean flag indicating whether a password must contain at least one special character (e.g., !, @, #)./// </summary>
        public bool SpecialChar { get; set; }
        /// <summary>/// Number of previous passwords that the user cannot reuse (e.g., last 5 passwords)./// </summary>
        public int LastPassword { get; set; }
        /// <summary>/// modifiedby for app user/// </summary>
        public int ModifiedBy { get; set; }

        

    }
}
