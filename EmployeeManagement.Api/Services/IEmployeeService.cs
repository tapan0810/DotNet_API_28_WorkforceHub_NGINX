using EmployeeManagement.Api.DTOs;
namespace EmployeeManagement.Api.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync();
    Task<EmployeeResponseDto?> GetByIdAsync(int id);
    Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
    Task<bool> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<bool> DeleteAsync(int id);
}