using System;
using System.Collections.Generic;

namespace ToolVehicleTaxSystem
{
    // Base Class
    abstract class ToolVehicle
    {
        public int VehicleID { get; set; }
        public string RegNo { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public decimal BasePrice { get; set; }
        public string VehicleType { get; set; }

        // Static Properties
        public static int TotalVehicles { get; private set; }
        public static int TotalTaxPayingVehicles { get; protected set; }
        public static int TotalNonTaxPayingVehicles { get; protected set; }
        public static decimal TotalTaxCollected { get; protected set; }

        public ToolVehicle(int vehicleID, string regNo, string model,
                           string brand, decimal basePrice, string vehicleType)
        {
            VehicleID = vehicleID;
            RegNo = regNo;
            Model = model;
            Brand = brand;
            BasePrice = basePrice;
            VehicleType = vehicleType;

            TotalVehicles++;
        }

        public abstract void PayTax();

        public void PassWithoutPaying()
        {
            TotalNonTaxPayingVehicles++;
            Console.WriteLine($"{VehicleType} ({RegNo}) passed without paying tax.");
        }
    }

    // Car Class
    class Car : ToolVehicle
    {
        public Car(int vehicleID, string regNo, string model,
                   string brand, decimal basePrice)
            : base(vehicleID, regNo, model, brand, basePrice, "Car")
        {
        }

        public override void PayTax()
        {
            decimal tax = 2m;
            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Car ({RegNo}) paid tax: ${tax}");
        }
    }

    // Bike Class
    class Bike : ToolVehicle
    {
        public Bike(int vehicleID, string regNo, string model,
                    string brand, decimal basePrice)
            : base(vehicleID, regNo, model, brand, basePrice, "Bike")
        {
        }

        public override void PayTax()
        {
            decimal tax = 1m;
            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Bike ({RegNo}) paid tax: ${tax}");
        }
    }

    // Heavy Vehicle Class
    class HeavyVehicle : ToolVehicle
    {
        public HeavyVehicle(int vehicleID, string regNo, string model,
                            string brand, decimal basePrice)
            : base(vehicleID, regNo, model, brand, basePrice, "Heavy Vehicle")
        {
        }

        public override void PayTax()
        {
            decimal tax = 4m;
            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Heavy Vehicle ({RegNo}) paid tax: ${tax}");
        }
    }

    class Program
    {
        static List<ToolVehicle> vehicles = new List<ToolVehicle>();

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== Tool Vehicle Tax Management System =====");
                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. Pay Tax");
                Console.WriteLine("3. Pass Without Paying");
                Console.WriteLine("4. Show Report");
                Console.WriteLine("5. Exit");
                Console.Write("Enter Choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddVehicle();
                        break;

                    case 2:
                        PayTax();
                        break;

                    case 3:
                        PassWithoutPaying();
                        break;

                    case 4:
                        ShowReport();
                        break;

                    case 5:
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }

            } while (choice != 5);
        }

        static void AddVehicle()
        {
            Console.WriteLine("\n1. Car");
            Console.WriteLine("2. Bike");
            Console.WriteLine("3. Heavy Vehicle");

            Console.Write("Select Vehicle Type: ");
            int type = Convert.ToInt32(Console.ReadLine());

            Console.Write("Vehicle ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Registration No: ");
            string regNo = Console.ReadLine();

            Console.Write("Model: ");
            string model = Console.ReadLine();

            Console.Write("Brand: ");
            string brand = Console.ReadLine();

            Console.Write("Base Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            ToolVehicle vehicle = null;

            switch (type)
            {
                case 1:
                    vehicle = new Car(id, regNo, model, brand, price);
                    break;

                case 2:
                    vehicle = new Bike(id, regNo, model, brand, price);
                    break;

                case 3:
                    vehicle = new HeavyVehicle(id, regNo, model, brand, price);
                    break;

                default:
                    Console.WriteLine("Invalid Vehicle Type!");
                    return;
            }

            vehicles.Add(vehicle);
            Console.WriteLine("Vehicle Added Successfully!");
        }

        static void PayTax()
        {
            Console.Write("Enter Vehicle ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            ToolVehicle vehicle = vehicles.Find(v => v.VehicleID == id);

            if (vehicle != null)
                vehicle.PayTax();
            else
                Console.WriteLine("Vehicle Not Found!");
        }

        static void PassWithoutPaying()
        {
            Console.Write("Enter Vehicle ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            ToolVehicle vehicle = vehicles.Find(v => v.VehicleID == id);

            if (vehicle != null)
                vehicle.PassWithoutPaying();
            else
                Console.WriteLine("Vehicle Not Found!");
        }

        static void ShowReport()
        {
            Console.WriteLine("\n===== SYSTEM REPORT =====");
            Console.WriteLine($"Total Vehicles: {ToolVehicle.TotalVehicles}");
            Console.WriteLine($"Tax Paying Vehicles: {ToolVehicle.TotalTaxPayingVehicles}");
            Console.WriteLine($"Non Tax Paying Vehicles: {ToolVehicle.TotalNonTaxPayingVehicles}");
            Console.WriteLine($"Total Tax Collected: ${ToolVehicle.TotalTaxCollected}");
        }
    }
}