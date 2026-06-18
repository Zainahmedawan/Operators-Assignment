using System;

namespace EmployeeComparisonApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create first Employee object
            Employee employee1 = new Employee();

            // Assign values to employee1 properties
            employee1.Id = 1;
            employee1.FirstName = "John";
            employee1.LastName = "Smith";

            // Create second Employee object
            Employee employee2 = new Employee();

            // Assign values to employee2 properties
            employee2.Id = 1;
            employee2.FirstName = "Jane";
            employee2.LastName = "Doe";

            // Compare the two Employee objects using overloaded == operator
            bool areEqual = employee1 == employee2;

            // Display comparison result
            Console.WriteLine("Employee 1 ID: " + employee1.Id);
            Console.WriteLine("Employee 2 ID: " + employee2.Id);
            Console.WriteLine("Are employees equal? " + areEqual);

            // Compare using != operator
            bool areNotEqual = employee1 != employee2;

            // Display result of != comparison
            Console.WriteLine("Are employees not equal? " + areNotEqual);

            // Keep console window open until user presses a key
            Console.ReadKey();
        }
    }
}
