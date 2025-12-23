using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService
    {
        private readonly List<Employee> _employees = new();

        public EmployeeService()
        {
            // Seed with sample data
            _employees.Add(new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 50000 });
            _employees.Add(new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 60000 });
            _employees.Add(new Employee { Id = 3, Name = "Goutham", Department = "Ops", Salary = 70000 });
        }

        public List<Employee> GetAll() => _employees;

        public Employee GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

        public void Add(Employee employee)
        {
            employee.Id = _employees.Max(e => e.Id) + 1;
            _employees.Add(employee);
        }

        public void Update(Employee employee)
        {
            var existing = GetById(employee.Id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Department = employee.Department;
                existing.Salary = employee.Salary;
            }
        }

        public void Delete(int id)
        {
            var employee = GetById(id);
            if (employee != null)
                _employees.Remove(employee);
        }
    }
}
