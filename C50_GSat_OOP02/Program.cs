using System.Globalization;

namespace C50_GSat_OOP02
{
    internal class Program
    {
        // Build a console application that:
        // 1-2) creates a DeliveryCenter and reads its name,
        // 3-6) creates a Standard, an Express and an International shipment from the user data,
        // 7-8) adds them to the center and prints them,
        // 9) searches for a shipment using the tracking code indexer,
        // 10-11) removes a shipment using its tracking code and prints the remaining shipments.
        static void Main(string[] args)
        {
            // Use '.' as the decimal separator on every machine.
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // 1 + 2) Create a DeliveryCenter and read its name.
            DeliveryCenter center = new DeliveryCenter();
            center.CenterName = ReadText("Enter Delivery Center Name: ");
            Console.WriteLine();

            // 3 + 4 + 5 + 6) Read the data and create one shipment of each type.
            Console.WriteLine("Enter Standard Shipment Data");
            StandardShipment standard = ReadStandardShipment();
            Console.WriteLine();

            Console.WriteLine("Enter Express Shipment Data");
            ExpressShipment express = ReadExpressShipment();
            Console.WriteLine();

            Console.WriteLine("Enter International Shipment Data");
            InternationalShipment international = ReadInternationalShipment();
            Console.WriteLine();

            // 7) Add the shipments to the delivery center.
            // Each child object is also a Shipment, so it can be passed as a Shipment.
            AddToCenter(center, standard);
            AddToCenter(center, express);
            AddToCenter(center, international);
            Console.WriteLine();

            // 8) Print all shipments.
            PrintHeader($"Delivery Center : {center.CenterName}");
            center.PrintAllShipments();

            // 9) Search for a shipment using the tracking code indexer.
            string searchCode = ReadText("Enter Tracking Code to Search: ");
            Shipment? found = center[searchCode];

            if (found == null)
                Console.WriteLine("Shipment not found.");
            else
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");

            Console.WriteLine();

            // 10) Remove one shipment using its tracking code.
            string removeCode = ReadText("Enter Tracking Code to Remove: ");

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine();

            // 11) Print the remaining shipments.
            PrintHeader("Remaining Shipments");
            center.PrintAllShipments();
        }

        static void AddToCenter(DeliveryCenter center, Shipment shipment)
        {
            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full.");
        }

        static void PrintHeader(string title)
        {
            Console.WriteLine("========================================");
            Console.WriteLine(title);
            Console.WriteLine("========================================");
            Console.WriteLine();
        }

        // Each ReadXxx method reads the data of one shipment and creates it.
        // Invalid values are rejected inside the classes, which keep their default values.
        static StandardShipment ReadStandardShipment()
        {
            string trackingCode = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight: ");
            decimal deliveryFee = ReadDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();

            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }

        static ExpressShipment ReadExpressShipment()
        {
            string trackingCode = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight: ");
            decimal deliveryFee = ReadDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            decimal extraFee = ReadDecimal("Extra Fee: ");

            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
        }

        static InternationalShipment ReadInternationalShipment()
        {
            string trackingCode = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight: ");
            decimal deliveryFee = ReadDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            string destinationCountry = ReadText("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ");

            return new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee);
        }

        static DeliveryAddress ReadAddress()
        {
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int buildingNumber = ReadInt("Building Number: ");

            return new DeliveryAddress(city, street, buildingNumber);
        }

        static string ReadText(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? string.Empty;
        }

        // The ReadXxx methods ask again until the user enters a valid number.
        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
                    return value;

                Console.WriteLine("Invalid number. Please try again.");
            }
        }

        static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
                    return value;

                Console.WriteLine("Invalid number. Please try again.");
            }
        }
    }
}
