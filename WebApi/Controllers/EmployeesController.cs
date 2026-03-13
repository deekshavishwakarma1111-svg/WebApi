using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class EmployeesController : ApiController
    {
        public static List<Employee> EmployeesList = new List<Employee>
        {
            new Employee { ID = 1001, Name = "John Doe", City = "New York", IsActive = true},
            new Employee { ID = 1002, Name = "Jane Smith", City = "Los Angeles", IsActive = false},
            new Employee { ID = 1003, Name = "Bob Johnson", City = "Chicago", IsActive = true},
            new Employee { ID = 1004, Name = "Ramesh", City = "Jaipur", IsActive = true},
            new Employee { ID = 1005, Name = "Mohan", City = "Noida", IsActive = false},
        };

        //GET : api/Employees
        public List<Employee> Get()
        {
            return EmployeesList;
        }

        //GET : api/Employees/1001
        public Employee Get(int id)
        {
            return EmployeesList.FirstOrDefault(e => e.ID == id);
        }

        //POST : api/Employees
        public void Post(Employee employee)
        {
            EmployeesList.Add(employee);
        }

        //PUT : api/Employees/1001
        public void Put(int id, Employee employee)
        {
            var emp = EmployeesList.FirstOrDefault(e => e.ID == id);
            if (emp != null)
            {
                emp.Name = employee.Name;
                emp.City = employee.City;
                emp.IsActive = employee.IsActive;
            }
        }

        //DELETE : api/Employees/1001
        public void Delete(int id)
        {
            var emp = EmployeesList.FirstOrDefault(e => e.ID == id);
            if(emp != null)
            {
                EmployeesList.Remove(emp);
            }
        }
    }
}
 