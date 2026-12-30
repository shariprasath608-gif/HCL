using System.ComponentModel.DataAnnotations;

namespace EmployeeApi.Models;

public class EmployeeRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string EmployeeName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999.99")]
    public decimal Salary { get; set; }

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

    [Required]
    public DateTime? JoiningDate { get; set; }
}
