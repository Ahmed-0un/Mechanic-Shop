using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MechanicShop.Domain.Employees
{
    public sealed class EmployeeErrors
    {
        public static readonly Error IdRequired =
    Error.Validation("Employee.Id.Required", "Employee Id is required.");


        public static Error FirstNameRequired =>
     Error.Validation("First_Name_Required", "First Name is required");


        public static Error LastNameRequired =>
     Error.Validation("Last_Name_Required", "Last Name is required");


        public static Error RoleInvalid =>
    Error.Validation("Employee.Role.Invalid", "Invalid role assigned to employee.");

    }
}
