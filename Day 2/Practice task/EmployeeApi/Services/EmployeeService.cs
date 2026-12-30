using EmployeeApi.Models;

namespace EmployeeApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> employees = new();
    private readonly object sync = new();
    private int nextId = 1;

    public IReadOnlyList<Employee> GetAll()
    {
        lock (sync)
        {
            return employees.ToArray();
        }
    }

    public Employee? GetById(int id)
    {
        lock (sync)
        {
            return employees.FirstOrDefault(e => e.EmployeeId == id);
        }
    }

    public Employee Create(EmployeeRequest request)
    {
        lock (sync)
        {
            var employee = new Employee(nextId++, request.EmployeeName,
                request.Salary, request.DepartmentId, request.JoiningDate!.Value);
            employees.Add(employee);
            return employee;
        }
    }

    public Employee? Update(int id, EmployeeRequest request)
    {
        lock (sync)
        {
            int index = employees.FindIndex(e => e.EmployeeId == id);
            if (index == -1)
                return null;

            var employee = new Employee(id, request.EmployeeName,
                request.Salary, request.DepartmentId, request.JoiningDate!.Value);
            employees[index] = employee;
            return employee;
        }
    }

    public bool Delete(int id)
    {
        lock (sync)
        {
            return employees.RemoveAll(e => e.EmployeeId == id) > 0;
        }
    }
}
