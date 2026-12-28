using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Services;

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _context;

    public EmployeeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            Name=dto.Name,
            Email=dto.Email,
            Department=dto.Department,
            Salary=dto.Salary,
            CreatedAt=DateTime.UtcNow
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return new EmployeeResponseDto
        {
            Id= employee.Id,
            Name=employee.Name,
            Email=employee.Email,
            Department=employee.Department,
            Salary=employee.Salary,
            CreatedAt=employee.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if(employee is null ) return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync()
    {
        return await _context.Employees
                .AsNoTracking()
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Department = e.Department,
                    Salary = e.Salary,
                    CreatedAt = e.CreatedAt
                }).ToListAsync();
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Employees
                        .AsNoTracking()
                        .Where(e=>e.Id==id)
                        .Select(e=> new EmployeeResponseDto
                        {
                            Id = e.Id,
                            Name=e.Name,
                            Email=e.Email,
                            Department=e.Department,
                            Salary=e.Salary,
                            CreatedAt=e.CreatedAt
 
                        }).FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees.FindAsync(id);

        if(employee is null ) return false;

        employee.Name = dto.Name;
        employee.Email = dto.Email;
        employee.Department= dto.Department;
        employee.Salary= dto.Salary;

        await _context.SaveChangesAsync();
        return true;
    }
}