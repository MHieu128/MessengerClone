using System;
using MessengerAPI.Common;
using MessengerAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MessengerAPI.Endpoints;

public static class AccountEndpoints
{
    public static RouteGroupBuilder MapAccountEndpoints(this WebApplication app)
    {
        var accountGroup = app.MapGroup("/api/account").WithTags("account");

        accountGroup.MapPost("/register", async (HttpContext httpContext, UserManager<AppUser> userManager,
        [FromForm] string fullName, [FromForm] string email, [FromForm] string password, [FromForm] string userName) =>
        {
            var userExists = await userManager.FindByEmailAsync(email);
            if (userExists is not null)
            {
                return Results.BadRequest(new { Message = "User already exists." });
            }

            var user = new AppUser
            {
                FullName = fullName,
                Email = email,
                UserName = userName
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                return Results.BadRequest(Response<string>.Failure("User registration failed."));
            }
            
            return Results.Ok(Response<string>.Success("User registered successfully."));
        }).DisableAntiforgery();

        return accountGroup;
    }
}
