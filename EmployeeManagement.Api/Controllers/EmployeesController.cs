using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    //Get: api/employees
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employee = await _employeeService.GetAllAsync();
        return Ok(employee);
    }

    //Get: api/employees/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);

        return employee is null ? NotFound(new { message = "Employee not found." }) : Ok(employee);
    }

    //POST: api/employee
    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        var employee = await _employeeService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = employee.Id },
            employee
        );
    }

    //PUT: api/employees/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateEmployeeDto dto)
    {
        var updated = await _employeeService.UpdateAsync(id, dto);

        return !updated ? NotFound(new { message = "Employee not found" }) : NoContent();
    }

    //DELETE : api/employees/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _employeeService.DeleteAsync(id);

        return !employee ? NotFound(new { message = "Employee not found." }) : NoContent();
    }
}