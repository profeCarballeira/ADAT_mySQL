using System;
using System.Collections.Generic;
using System.Text;

namespace _07_CRUD_MVC_navegacion.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime BirthDate { get; set; }
    }
}
