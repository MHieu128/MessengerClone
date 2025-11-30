using System;
using Microsoft.AspNetCore.Identity;

namespace MessengerAPI.Models;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? ProfilePictureUrl { get; set; }
}
