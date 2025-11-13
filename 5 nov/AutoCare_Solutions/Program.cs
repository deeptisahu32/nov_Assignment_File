using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCare_Solutions
{

    // Base Class: Vehicle
    public class Vehicle
    {
        private string registrationNumber;
        private int serviceCount;

        // Base class constructor
        public Vehicle(string regNo)
        {
            registrationNumber = regNo;
            serviceCount = 0;
            Console.WriteLine("Base class Vehicle constructor called.");
        }

        // Private method: internal check
        private void InternalCheck()
        {
            Console.WriteLine("Private: Internal vehicle check completed.");
        }

        // Protected method: reusable for child classes
        protected void DisplayBasicInfo()
        {
            Console.WriteLine($"Protected: Registration Number: {registrationNumber}, Service Count: {serviceCount}");
        }

        // Public method: accessible outside
        public void ShowRegistration()
        {
            Console.WriteLine($"Public: Vehicle Registration: {registrationNumber}");
        }

        // Public method to update service count
        public void UpdateServiceCount()
        {
            serviceCount++;
            Console.WriteLine($"Public: Service count updated to {serviceCount}");
        }

        // Method to allow Car class to use private InternalCheck
        protected void PerformInternalCheck()
        {
            InternalCheck();
        }
    }

    // Derived Class: Car
    public class Car : Vehicle
    {
        private string modelName;

        // Derived class constructor calls base constructor
        public Car(string regNo, string model) : base(regNo)
        {
            modelName = model;
            Console.WriteLine("Derived class Car constructor called.");
        }

        // Public method: Display car info
        public void DisplayVehicleInfo()
        {
            Console.WriteLine($"Public: Car Model: {modelName}");
            DisplayBasicInfo(); // Call protected method from base
        }

        // Public method: Perform inspection
        public void PerformInspection()
        {
            Console.WriteLine("Public: Performing car inspection...");
            PerformInternalCheck(); // Calls base class private helper via protected method
        }

        // Public method: Perform maintenance
        public void PerformMaintenance()
        {
            Console.WriteLine("Public: Performing car maintenance...");
            UpdateServiceCount(); // Update service count
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("=== AutoCare Solutions ===");

            // Create Car object
            Car myCar = new Car("TN09AB1234", "Honda City");

            Console.WriteLine("\n--- Workflow ---");
            myCar.ShowRegistration();       // Public method from base
            myCar.DisplayVehicleInfo();     // Public method from derived
            myCar.PerformInspection();      // Calls private + protected
            myCar.PerformMaintenance();     // Updates service count

        }
    }
}
