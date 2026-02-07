using System;
using System.Collections.Generic;

namespace CQRS.Domain.Entities;

public partial class User
{
    public int UserId { get; set; }

    public Guid UserGuid { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime? DateOfBirth { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? LastLogin { get; set; }
}
