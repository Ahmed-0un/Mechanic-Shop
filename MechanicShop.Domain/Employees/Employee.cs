using MechanicShop.Domain.Abstraction;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Employees
{
    public sealed class Employee : AuditTableEntity
    {
        public string FirstName { get; }
        public string LastName { get; }
        public Role Role { get; }
        public string FullName => $"{FirstName} {LastName}";


        #pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private Employee() { }

        private Employee (Guid Id,string FirstName, string LastName, Role Role):base(Id)
        {
            this.FirstName=FirstName;
            this.LastName=LastName;
            this.Role = Role;
        }


        public static Result <Employee> Create (Guid Id, string FirstName, string LastName, Role Role)
        {
            if(Id == Guid.Empty)
                return EmployeeErrors.IdRequired;

            if (string.IsNullOrWhiteSpace(FirstName))
                return EmployeeErrors.FirstNameRequired;

            if (string.IsNullOrWhiteSpace(LastName))
                return EmployeeErrors.LastNameRequired;

            if (!Enum.IsDefined(Role))
            {
                return EmployeeErrors.RoleInvalid;
            }

            return new Employee(Id,FirstName, LastName,Role);
        }


    }
}
