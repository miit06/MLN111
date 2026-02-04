using System;
using System.Collections.Generic;

namespace Mln111.Models;

public partial class Account
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public string? Role { get; set; }

    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
}
