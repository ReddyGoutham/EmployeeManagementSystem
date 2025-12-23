namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }      // Primary key
        public string Name { get; set; } // Employee name
        public string Department { get; set; }
        public decimal Salary { get; set; }
    }
}
