using AutoMapper;
using Entities.Models.AppUser;
using Interfaces;
using MediatR;
using Services;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using static Application.Modules.AppUser.Commands.AppUserCommands;

namespace Application.Modules.AppUser.Handler;

public class UpdateAppUserHandler(
    IAppUser repository,
    IMapper mapper,
    IPasswordValidationService passwordValidationService)
    : IRequestHandler<UpdateAppUserCommand, bool>
{
    public async Task<bool> Handle(UpdateAppUserCommand request, CancellationToken cancellationToken)
    {
        // Validate ID
        if (request.AppUser.ID == 0)
            throw new ArgumentOutOfRangeException(nameof(request.AppUser.ID), "User ID is required.");


        // Validate Phone
        ValidatePhoneNumber(request.AppUser.PhoneNo);

       
        // Completely block password field in Update API
        if (request.AppUser.Password != null)
        {
            throw new ValidationException("Password cannot be changed using Update API.");
        }

        var appUser = mapper.Map<AppUserModel>(request.AppUser);
        return await repository.UpdateAppUser(appUser);
    }

    private async Task ValidateEmailAsync(string email, int userId)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("Email is required.");

        var emailValidator = new EmailAddressAttribute();
        if (!emailValidator.IsValid(email))
            throw new ValidationException("Invalid email address format.");

        var exists = await repository.GetUserByEmailForUpdate(email, userId);
        if (exists > 0)
            throw new InvalidOperationException("Email already exists for another user.");
    }

    private static void ValidatePhoneNumber(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            throw new ValidationException("Phone number is required.");

        phone = phone.Trim();

        // Must start with +
        if (!phone.StartsWith("+"))
            throw new ValidationException(
                "Phone number must include a country code and start with '+'.");

        // Extract digits after +
        var digits = phone.Substring(1);

        // Only digits allowed
        if (!Regex.IsMatch(digits, @"^\d+$"))
            throw new ValidationException(
                "Phone number must contain only digits after the country code prefix '+'.");

        // E.164 length check (7–15 digits)
        if (digits.Length < 7 || digits.Length > 15)
            throw new ValidationException(
                "Phone number must be between 7 and 15 digits after the country code (E.164 standard).");

        // Not all zeros
        if (Regex.IsMatch(digits, @"^0+$"))
            throw new ValidationException(
                "Phone number must not consist entirely of zeros.");
    }
}