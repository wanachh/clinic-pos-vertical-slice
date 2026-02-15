using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Models;

public class Tenant { 
    public Guid Id { get; set; } 
    public string Name { get; set; } = string.Empty; 
}

public class Branch
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class User
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Role { get; set; } = "Viewer";
}