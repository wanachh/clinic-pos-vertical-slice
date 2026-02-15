using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Services
{
    public class CurrentContext : ICurrentContext
    {
        public Guid TenantId { get; private set; }
        public Guid UserId { get; private set; }
        public string Role { get; private set; } = "Viewer";
        public void Set(Guid t, Guid u, string r) { TenantId = t; UserId = u; Role = r; }
    }
}