using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem
{

     //Part 02 : Practical===================================================================================================================================

    //2.Ceate a Shipment struct 
    public struct Shipment
    {
        //1===================================================================================================================

        //Private fields______________________________________________________________________
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;


        //Destination (DeliveryAddress) property______________________________________________
        public DeliveryAddress Destination { readonly get; set; }


        //Proper encapsulation using public properties_____________________________________________________________

        //Tracking Code_______________________________________________________________________
        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }
        }


        //Description_________________________________________________________________________
        public string Description
        {
            readonly get
            {
                return _description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }


        //Weight______________________________________________________________________________
        public double Weight
        {
            readonly get
            {
                return _weight;
            }

            set
            {
                if (value > 0)
                    _weight = value;
            }
        }


        //Delivery Fee_________________________________________________________________________
        public decimal DeliveryFee
        {
            readonly get
            {
                return _deliveryFee;
            }

            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }


        //Estimated Cost_________________________________________________________________________
        public readonly decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }




        //2. Add constructor overloading to Shipment ==============================================================================

        //The first constructor___________________________________________
        public Shipment(string trackingCode)
            : this(
                trackingCode,
                "Unknown",
                1,
                50,
                default)
        {
        }
        //The second constructor___________________________________________
        public Shipment(string trackingCode, string description, double weight, 
                                                    decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be empty.", nameof(trackingCode));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.", nameof(description));

            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than zero.");

            if (deliveryFee <= 0)
                throw new ArgumentOutOfRangeException(nameof(deliveryFee), "Delivery fee must be greater than zero.");

            _trackingCode = trackingCode;
            _description = description;
            _weight = weight;
            _deliveryFee = deliveryFee;
            Destination = destination;
        }





        //3. Add the following methods to Shipment===================================================================================

        //Method one (Update Delivery Fee)________________________________
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }


        //Method two (Print Shipment)_____________________________________
        public readonly void PrintShipment()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("--------------------------------");
        }
    }
}
