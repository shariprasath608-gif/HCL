using EmployeeApi.Models;
using EmployeeApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        this.employeeService = employeeService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<Employee>> GetAll()
    {
        return Ok(employeeService.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Employee> GetById(int id)
    {
        var employee = employeeService.GetById(id);
        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    public ActionResult<Employee> Create(EmployeeRequest request)
    {
        var employee = employeeService.Create(request);
        return CreatedAtAction(nameof(GetById),
            new { id = employee.EmployeeId }, employee);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Employee> Update(int id, EmployeeRequest request)
    {
        var employee = employeeService.Update(id, request);
        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!employeeService.Delete(id))
            return NotFound();

        return NoContent();
    }
}
