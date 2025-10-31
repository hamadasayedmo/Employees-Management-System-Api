using API_Implemantion.Exceptions;
using API_Implemantion.Models;
using API_Implemantion.Repositories.Interfaces;
using API_Implemantion.Services.Interfaces;

namespace API_Implemantion.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }


        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();

            if (employees == null || !employees.Any())
                throw new NotFoundException("No employees found");

            return employees;
        }


        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            if (id <= 0)
                throw new BadRequestException("Invalid employee ID");

            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (employee == null)
                throw new NotFoundException($"Employee with ID {id} was not found");

            return employee;
        }


        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            if (employee == null)
                throw new BadRequestException("Employee data is required");

            var created = await _employeeRepository.AddEmployeeAsync(employee);

            if (created == null)
                throw new BadRequestException("Failed to create employee");

            return created;
        }


        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            if (employee == null)
                throw new BadRequestException("Employee data is required");

            if (employee.Id <= 0)
                throw new BadRequestException("Invalid employee ID");

            var updated = await _employeeRepository.UpdateEmployeeAsync(employee);

            if (updated == null)
                throw new NotFoundException($"Employee with ID {employee.Id} not found for update");

            return updated;
        }


        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            if (id <= 0)
                throw new BadRequestException("Invalid employee ID");

            var deleted = await _employeeRepository.DeleteEmployeeAsync(id);

            if (!deleted)
                throw new NotFoundException($"Employee with ID {id} not found for deletion");

            return true;
        }
    }
}