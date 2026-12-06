using System.Net;

namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1 
            #region Q1
            // a) class is a reference type -struct is a value type.
            // class support inheritance - struct don't support

            // b) because they provide better flexibility and maintainability and object management especially when working with complex systems as it support inheritance and polymorphism.

            #endregion

            #region Q2
            // a) shipment 
            // b)ExpressShipment
            // c) trackingCode
            // d) because it promotes code reusability, maintainability, and consistency.
            #endregion

            #endregion

            #region part2
            DeliveryCenter center = new DeliveryCenter();
            center.CurrentName = ReadNonEmptyString("Enter the name of the delivery center: ");


            Console.WriteLine("Enter Standard Shipment Data");

            string standardCode = ReadNonEmptyString("Tracking Code: ");

            string standardDescription = ReadNonEmptyString("Description: ");

            decimal standardWeight = ReadPositiveDecimal("Weight: ");

            decimal standardFee = ReadPositiveDecimal("Delivery Fee: ");

            StandardShipment standardShipment = new StandardShipment(standardCode, standardDescription, (double)standardWeight, standardFee, new DeliveryAddress());

            /////////////////////////////////////// express shipment data

            Console.WriteLine("\nEnter Express Shipment Data");

            string expressCode = ReadNonEmptyString("Tracking Code: ");

            string expressDescription = ReadNonEmptyString("Description: ");

            decimal expressWeight = ReadPositiveDecimal("Weight: ");

            decimal expressFee = ReadPositiveDecimal("Delivery Fee: ");

            decimal extraFee = ReadNonNegativeDecimal("Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                expressCode,
                expressDescription,
                (double)expressWeight,
                expressFee,
                new DeliveryAddress(),
                extraFee
            );
            /////////////////////////////////////// international shipment data

            Console.WriteLine("\nEnter International Shipment Data");

            string internationalCode = ReadNonEmptyString("Tracking Code: ");

            string internationalDescription = ReadNonEmptyString("Description: ");

            decimal internationalWeight = ReadPositiveDecimal("Weight: ");

            decimal internationalFee = ReadPositiveDecimal("Delivery Fee: ");

            string country = ReadNonEmptyString("Destination Country: ");

            decimal customsFee = ReadNonNegativeDecimal("Customs Fee: ");

            InternationalShipment international =
                new InternationalShipment(
                    internationalCode,
                    internationalDescription,
                    (double)internationalWeight,
                    internationalFee,
                    new DeliveryAddress(),
                    country,
                    customsFee
                );


            //*****************************************7. Add the shipments to the delivery center. 
            if (center.AddShipment(standardShipment))
            {
                Console.WriteLine("Standard shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Failed to add standard shipment.");
            }
            if(center.AddShipment(international))
            {
                Console.WriteLine("International shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Failed to add international shipment.");
            }

            if (center.AddShipment(express))
            {
                Console.WriteLine("Express shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Failed to add express shipment.");
            }


            //*******************************************8. Print all shipments
            center.PrintAllShipments();

            //**********************************************9. Search for a shipment using the existing tracking code indexer. 

            string searchCode = ReadNonEmptyString("\nEnter a tracking code to search for: ");

            if(center[searchCode] != null)
            {
                Console.WriteLine($"Shipment with tracking code {searchCode} found.");
                center[searchCode].PrintShipment();
            }
            else
            {
                Console.WriteLine($"Shipment with tracking code {searchCode} not found.");
            }

            //**********************************************10. Remove one shipment using its tracking code. 

            string removeCode = ReadNonEmptyString("\nEnter a tracking code to remove: ");
            if(center.RemoveShipment(removeCode))
            {
                Console.WriteLine($"Shipment with tracking code {removeCode} removed successfully.");
            }
            else
            {
                Console.WriteLine($"Shipment with tracking code {removeCode} not found.");
            }
            //**********************************************11. Print reamaining shipments
            Console.WriteLine("=============================");
            Console.WriteLine("\nRemaining Shipments:");
            Console.WriteLine("=============================");
            center.PrintAllShipments();
            #endregion

        }


        static string ReadNonEmptyString(string message)
        {
            Console.Write(message);
            string value = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                Console.Write(message);
                value = Console.ReadLine();
            }
            return value;
        }

        static decimal ReadNonNegativeDecimal(string message)
        {
            Console.Write(message);
            decimal value;
            while (!decimal.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("Input must be a non-negative decimal. Please try again.");
                Console.Write(message);
            }
            return value;
        }

        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            Console.Write(message);

            while (!decimal.TryParse(Console.ReadLine(), out value)
                   || value <= 0)
            {
                Console.Write("Invalid input. Enter a number greater than 0: ");
            }

            return value;
        }

    }
}
