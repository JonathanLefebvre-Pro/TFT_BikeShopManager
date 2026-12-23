using BikeShopManager.Domain.Entities.Shared;
using BikeShopManager.Domain.Interfaces;

namespace BikeShopManager.Domain.Entities;

public sealed class EmployeeRole : IAudit
{
    private EmployeeRole(int employeeId, int roleId)
    {
        EmployeeId = employeeId;
        RoleId = roleId;
    }

    public int EmployeeId { get; private set; }
    public int RoleId { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public static EmployeeRole Create(int employeeId, int roleId)
    {
        //TODO : Validate inputs
        EmployeeRole employeeRole = new EmployeeRole(employeeId, roleId);

        //TODO : Raise domain event

        return employeeRole;
    }

    public void Update(int employeeId, int roleId)
    {
        EmployeeId = employeeId;
        RoleId = roleId;

        UpdatedAt = DateTime.UtcNow;
    }
}
