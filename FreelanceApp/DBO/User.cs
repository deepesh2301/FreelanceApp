using System;
using System.Collections.Generic;

namespace FreelanceApp.DBO;

public partial class User
{
    public int UserId { get; set; }

    public int? RoleId { get; set; }

    public string? UserName { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? PasswordHash { get; set; }

    public DateTime? LastActiveOn { get; set; }

    public string? ProfileImageUrl { get; set; }

    public string? BannerUrl { get; set; }

    public string? AboutMe { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual Role? Role { get; set; }
}
