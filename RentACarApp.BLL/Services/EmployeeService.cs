using AutoMapper;
using Microsoft.AspNetCore.Identity;
using RentACarApp.BLL.Dtos;
using RentACarApp.BLL.Services.Interfaces;
using RentACarApp.DAL.Entities;
using RentACarApp.DAL.Repositories.Interfaces;

namespace RentACarApp.BLL.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IGenericRepository<Employee> _employeeRepository;
    private readonly IMapper _mapper;
    private readonly UserManager<AppUser> _userManager;
    public EmployeeService(IGenericRepository<Employee> employeeRepository, UserManager<AppUser> userManager, IMapper mapper)
    {
        _employeeRepository = employeeRepository;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task AddEmployeeAsync(EmployeeDto employeeDto)
    {
        var employee = _mapper.Map<Employee>(employeeDto);
        var user = await _userManager.FindByEmailAsync(employeeDto.Email);
        if (user == null)
        {
            var appUser = new AppUser
            {
                UserName = employeeDto.Email.Split("@")[0],
                Email = employeeDto.Email,
                PhoneNumber = employeeDto.PhoneNumber
            };
            var result = await _userManager.CreateAsync(appUser, "Salam123!");
            if (result.Succeeded)
            {
                employee.UserId = appUser.Id;
            }
            else
            {
                throw new Exception("Failed to create user: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        await _employeeRepository.AddAsync(employee);
    }

    public async Task DeleteEmployeeAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee != null)
        {
            var user = await _userManager.FindByIdAsync(employee.UserId.ToString());
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            await _employeeRepository.DeleteAsync(id);
        }
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
    }

    public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        return _mapper.Map<EmployeeDto>(employee);
    }

    public async Task UpdateEmployeeAsync(int id, EmployeeDto employeeDto)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee != null)
        {
            var user = await _userManager.FindByIdAsync(employee.UserId.ToString());
            if (user != null)
            {
                user.Email = employeeDto.Email;
                user.PhoneNumber = employeeDto.PhoneNumber;
                await _userManager.UpdateAsync(user);
            }
            var updatedEmployee = _mapper.Map<Employee>(employeeDto);
            updatedEmployee.Id = id;
            updatedEmployee.UserId = employee.UserId;
            await _employeeRepository.UpdateAsync(id, updatedEmployee);
        }
    }
}
