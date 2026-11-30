using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace Route_course
{
    internal class Program
    {
        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return BuildingNumber + " " + Street + ", " + City;
            }
        }

        public struct Shipment
        {
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryFee;

            public string TrackingCode
            {
                get { return trackingCode; }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public decimal EstimatedCost
            {
                get { return DeliveryFee + ((decimal)Weight * 5); }
            }

            public Shipment(string trackingCode)
                : this(trackingCode, "Unknown", 1, 50,
                    new DeliveryAddress("Unknown", "Unknown", 0))
            {
            }

            public Shipment(string trackingCode, string description,
                double weight, decimal deliveryFee,
                DeliveryAddress destination)
            {
                trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                    ? "Unknown" : trackingCode;

                description = "Unknown";
                weight = 1;
                deliveryFee = 50;

                Destination = destination;

                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code:{TrackingCode} " );
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG ");
                Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost}  EGP" );
            }
        }

        public struct DeliveryCenter
        {
            private Shipment[] shipments;

            public DeliveryCenter()
            {
                shipments = new Shipment[10];
            }

            public Shipment this[int index]
            {
                get
                {
                    if (shipments != null &&
                        index >= 0 && index < shipments.Length)
                        return shipments[index];

                    return default;
                }

                set
                {
                    if (shipments != null &&
                        index >= 0 && index < shipments.Length)
                        shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    if (shipments != null)
                    {
                        for (int i = 0; i < shipments.Length; i++)
                        {
                            if (shipments[i].TrackingCode == trackingCode)
                                return shipments[i];
                        }
                    }

                    return default;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipments == null)
                    shipments = new Shipment[10];

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (string.IsNullOrEmpty(shipments[i].TrackingCode))
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }
        }
        static void Main(string[] args)
        {
            #region Question1
            //a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
            //DeliveryAddress is a struct so it is a value type When we copy it we get a new copy with the same values If we change the copy the original variable will not change.
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
            //Customer is a class so it is a reference type Both variables refer to the same object If we change the object using one variable the changes will also appear in the other variable.
            #endregion

            #region Question2
            //a) Identify at least three problems with this design from an encapsulation perspective.
            /*All fields are public so anyone can change their values.
              There is no validation to check if the values are correct.
              The data is not protected from wrong values.
              Anyone can change the fields directly without any control.*/

            //b) How can private fields and public properties improve this design?
            /*Private fields protect the data from direct access.
              Public properties allow us to read and change the data in a better way We can also use validation to make sure that the values are correct before saving them.*/
            #endregion

            #region Question3
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment " + (i + 1) + " Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, building);

                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }

            Console.WriteLine("--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine("--------------------");
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];

            if (!string.IsNullOrEmpty(found.TrackingCode))
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copied = original;

            copied.City = "Giza";
            copied.Street = "Makram Ebeid Street";
            copied.BuildingNumber = 20;

            Console.WriteLine("Original Address: " +
                original.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copied.GetFullAddress());
            #endregion
        }
    }
}
     
