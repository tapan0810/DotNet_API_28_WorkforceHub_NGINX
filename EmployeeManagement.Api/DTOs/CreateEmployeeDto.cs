using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs;

public class CreateEmployeeDto
{
    [Required]
    [MaxLength(100)]
    public string Name{get;set;}=string.Empty;
    [Required]
    [EmailAddress]
    public string Email{get;set;}=string.Empty;
    [Required]
    [MaxLength(100)]
    public string Department{get;set;}=string.Empty;
    [Range(1,10000000000)]
    public decimal Salary{get;set;}
}