
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee
                {
                    EmployeeID = 101,
                    Name = "Rahul",
                    Department = "IT",
                    Salary = 50000,
                    Email = "rahul@gmail.com"
                },

                new Employee
                {
                    EmployeeID = 102,
                    Name = "Amit",
                    Department = "HR",
                    Salary = 45000,
                    Email = "amit@gmail.com"
                },

                new Employee
                {
                    EmployeeID = 103,
                    Name = "Sneha",
                    Department = "Finance",
                    Salary = 60000,
                    Email = "sneha@gmail.com"
                },

                new Employee
                {
                    EmployeeID = 104,
                    Name = "Priya",
                    Department = "Marketing",
                    Salary = 55000,
                    Email = "priya@gmail.com"
                }
            };

            return View(employees);
        }
    }
}