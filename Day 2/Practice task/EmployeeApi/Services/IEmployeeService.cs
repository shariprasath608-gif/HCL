using EmployeeApi.Models;

namespace EmployeeApi.Services;

public interface IEmployeeService
{
    IReadOnlyList<Employee> GetAll();
    Employee? GetById(int id);
    Employee Create(EmployeeRequest request);
    Employee? Update(int id, EmployeeRequest request);
    bool Delete(int id);
}
