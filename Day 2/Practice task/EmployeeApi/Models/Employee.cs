namespace EmployeeApi.Models;

public record Employee(int EmployeeId, string EmployeeName, decimal Salary,
    int DepartmentId, DateTime JoiningDate);
