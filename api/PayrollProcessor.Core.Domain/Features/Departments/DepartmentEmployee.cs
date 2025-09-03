using System;

namespace PayrollProcessor.Core.Domain.Features.Departments;

public class DepartmentEmployee(Guid id)
{
    public Guid Id { get; } = id;
    public Guid EmployeeId { get; set; }
    public string Department { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Version { get; set; } = "";
}
