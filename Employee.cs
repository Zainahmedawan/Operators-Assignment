using System;

namespace EmployeeComparisonApp
{
    // Employee class represents an employee object
    public class Employee
    {
        // Property to store Employee ID
        public int Id { get; set; }

        // Property to store Employee First Name
        public string FirstName { get; set; }

        // Property to store Employee Last Name
        public string LastName { get; set; }

        // Overload the == operator to compare Employee objects by Id
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // Check if both objects are null
            if (ReferenceEquals(emp1, null) && ReferenceEquals(emp2, null))
            {
                return true;
            }

            // Check if one object is null
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
            {
                return false;
            }

            // Compare Employee IDs
            return emp1.Id == emp2.Id;
        }

        // Overload the != operator (required when overloading ==)
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // Return the opposite result of ==
            return !(emp1 == emp2);
        }

        // Override Equals method to match operator behavior
        public override bool Equals(object obj)
        {
            // Convert object to Employee type
            Employee employee = obj as Employee;

            // Return false if conversion fails
            if (employee == null)
            {
                return false;
            }

            // Compare Employee IDs
            return this.Id == employee.Id;
        }

        // Override GetHashCode when Equals is overridden
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
