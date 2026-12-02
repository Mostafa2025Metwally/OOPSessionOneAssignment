using System.Drawing;
using System.Security.Cryptography;
using System.Threading.Channels;

namespace SmartDeliveryManagementSystem
{
    //Part 01 : Theoretical Questions =====================================================================================================================

    //Q1________________________________________________________________________________________________________
    /*A-Answer:
        *       DeliveryAddress is a struct, which is a value type. Copying it creates an independent copy. 
        *       Modifying the copied variable does not affect the original variable.
        */

    /*B-Answer:
        *       Customer is a class, which is a reference type. Copying the variable copies its reference, 
        *       so modifying the object through one variable affects the other.
        */


    //Q2________________________________________________________________________________________________________
    /*A-Answer:
        *       1_All fields are public, so they can be modified directly.
        *       2_There is no validation to prevent empty descriptions.
        *       3_Weight and DeliveryFee could be negative or zero.
        *       4_The internal data is not protected.
        */


    /*B-Answer:
        *       We can make the fields private and properties public with validation inside their setters. 
        *       This protects the data, prevents invalid assignments, 
        *       and provides controlled access to the internal fields.
        */


    //Part 02 : Practical===================================================================================================================================
    internal class Program
    {

        static void Main(string[] args)
        {
            // a. Create DeliveryCenter__________________________________________________
            DeliveryCenter center = new DeliveryCenter();


            // b & c. Read and add three shipments_______________________________________

            Shipment[] shipments = new Shipment[3];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine()!;

                Console.Write("Description: ");
                string description = Console.ReadLine()!;

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine()!);

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

                Console.Write("City: ");
                string city = Console.ReadLine()!;

                Console.Write("Street: ");
                string street = Console.ReadLine()!;

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode, description, weight, deliveryFee, address);

                shipments[i] = shipment;

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }


            // e. Ask the user to enter a tracking code._________________________________
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine()!;


            //Print the shipment if found; otherwise print:Shipment not found.___________
            bool found = false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == searchCode)
                {
                    Console.WriteLine("\nShipment found:");
                    shipments[i].PrintShipment();

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Shipment not found.");
            }


            // h. Demonstrate the DeliveryAddress struct copy behavior._______________
            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress original =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copied = original;

            copied.City = "Cairo";
            copied.Street = "Makram Ebeid Street";
            copied.BuildingNumber = 20;

            Console.WriteLine("Original Address: " +
                original.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copied.GetFullAddress());
        }

    }
}