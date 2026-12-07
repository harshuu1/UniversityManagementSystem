using System.Linq;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using Entities.Models.PasswordPolicy;
using Entities.Models.Request;
using DTOs.PasswordPolicy;
using Interfaces;

namespace Services
{
    public interface IPasswordValidationService
    {
        List<string> ValidatePassword(string password, PasswordPolicyModel policy);
        bool IsPasswordValid(string password, PasswordPolicyModel policy);
        Task ValidatePasswordWithPolicyAsync(string password, string fieldName = "Password");
        Task<PasswordPolicyModel> GetPasswordPolicyAsync();
    }

    public class PasswordValidationService : IPasswordValidationService
    {
        private readonly IPasswordPolicy _passwordPolicyRepo;

        public PasswordValidationService(IPasswordPolicy passwordPolicyRepo)
        {
            _passwordPolicyRepo = passwordPolicyRepo;
        }

        public List<string> ValidatePassword(string password, PasswordPolicyModel policy)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(password))
            {
                errors.Add("Password is required.");
                return errors;
            } 
            // Space validation
            if (password.Contains(" "))
            {
                errors.Add("Password cannot contain spaces.");
            }

            // Length validation
            if (policy.MinLength > 0 && password.Length < policy.MinLength)
                errors.Add($"Password must be at least {policy.MinLength} characters.");

            if (policy.MaxLength.HasValue && policy.MaxLength > 0 && password.Length > policy.MaxLength)
                errors.Add($"Password must not exceed {policy.MaxLength} characters.");

            // REQUIRED validations
            if (policy.UpperCase && !password.Any(char.IsUpper))
                errors.Add("Password must contain at least one uppercase letter.");

            if (policy.LowerCase && !password.Any(char.IsLower))
                errors.Add("Password must contain at least one lowercase letter.");

            if (policy.Number && !password.Any(char.IsDigit))
                errors.Add("Password must contain at least one number.");

            if (policy.SpecialChar && !ContainsSpecialCharacter(password))
                errors.Add("Password must contain a special character (!@#$%^&*()_-{}:?).");

            if (policy.UpperCase && !password.Any(char.IsUpper))
                errors.Add("Password must contain at least one uppercase letter.");

            if (policy.LowerCase && !password.Any(char.IsLower))
                errors.Add("Password must contain at least one lowercase letter.");

            if (policy.Number && !password.Any(char.IsDigit))
                errors.Add("Password must contain at least one number.");

            if (policy.SpecialChar && !ContainsSpecialCharacter(password))
                errors.Add("Password must contain a special character (!@#$%^&*()_-{}:?).");
            return errors;
        }


        public bool IsPasswordValid(string password, PasswordPolicyModel policy)
            => ValidatePassword(password, policy).Count == 0;

        public async Task ValidatePasswordWithPolicyAsync(string password, string fieldName = "Password")
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException($"{fieldName} is required.");

            Console.WriteLine($"[ValidatePassword] Validating {fieldName}...");

            var policy = await GetPasswordPolicyAsync();
            var validationErrors = ValidatePassword(password, policy);

            if (validationErrors.Any())
            {
                var errorMessage = string.Join(" | ", validationErrors);
                Console.WriteLine($"[ValidatePassword] Validation failed: {errorMessage}");
                throw new ValidationException(errorMessage);
            }

            Console.WriteLine($"[ValidatePassword] {fieldName} validation passed.");
        }

        public async Task<PasswordPolicyModel> GetPasswordPolicyAsync()
        {
            Console.WriteLine("[GetPasswordPolicy] Starting...");

            var response = await _passwordPolicyRepo.GetPagedListAsync(
                new Request { Skip = 0, Take = 1 }
            );

            var result = response.ToResult();

            if (result == null)
                throw new InvalidOperationException("Response is null.");

            var dataProperty = result.GetType().GetProperty("Data");

            if (dataProperty == null)
                throw new InvalidOperationException("Response does not contain Data property.");

            var data = dataProperty.GetValue(result) as IList;

            if (data == null || data.Count == 0)
                throw new InvalidOperationException("Password policy not found.");

            var policyDto = data.Cast<PasswordPolicyGridDto>().First();

            Console.WriteLine($"[GetPasswordPolicy] DTO - MinLength={policyDto.MinLength}, MaxLength={policyDto.MaxLength}");

            var policyModel = new PasswordPolicyModel
            {
                MinLength = policyDto.MinLength,
                MaxLength = policyDto.MaxLength,
                UpperCase = policyDto.UpperCase,
                LowerCase = policyDto.LowerCase,
                Number = policyDto.Number,
                SpecialChar = policyDto.SpecialChar,
                Duration = policyDto.Duration,
                LastPassword = policyDto.LastPassword
            };

            Console.WriteLine($"[GetPasswordPolicy] Model - MinLength={policyModel.MinLength}, MaxLength={policyModel.MaxLength}, UpperCase={policyModel.UpperCase}, LowerCase={policyModel.LowerCase}, Number={policyModel.Number}, SpecialChar={policyModel.SpecialChar}");

            return policyModel;
        }


        private bool ContainsSpecialCharacter(string text)
        {
            string specialChars = "!@#$%^&*()_-{}:?";
            return text.Any(c => specialChars.Contains(c));
        }
    }
}