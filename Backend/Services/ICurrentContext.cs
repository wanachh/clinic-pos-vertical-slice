using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface ICurrentContext
    {
        Guid TenantId { get; }
        Guid UserId { get; }
        string Role { get; }
        void Set(Guid tenantId, Guid userId, string role);
    }
}