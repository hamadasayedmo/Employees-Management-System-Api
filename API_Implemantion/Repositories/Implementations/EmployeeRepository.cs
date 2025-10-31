using API_Implemantion.Data;
using API_Implemantion.Models;
using API_Implemantion.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_Implemantion.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }


        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }


        public async Task<Employee?> AddEmployeeAsync(Employee employee) 
        {
            await _context.Employees.AddAsync(employee);
            var result = await _context.SaveChangesAsync();

            if (result == 0)
                return null;

            return employee;
        }

        public async Task<Employee?> UpdateEmployeeAsync(Employee employee)
        {
            var existing = await _context.Employees.FindAsync(employee.Id);
            if (existing == null) return null;

            existing.Name = employee.Name;
            existing.Department = employee.Department;
            existing.BirthDate = employee.BirthDate;
            existing.Salary = employee.Salary;

            var result = await _context.SaveChangesAsync();
            
            if (result == 0)
                return null;

            return existing;
        }


        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}