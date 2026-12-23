namespace oop_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part_1

            #region question 1
            #region section a
            //When we copy it a new copy of its values is created
            //    Modifying the copied variable does not affect the original variable
            // becouse he is a value type
            #endregion
            #region section b
            //When we copy it, both variables refer to the same object in memory
            //becouse it is a reference type
            #endregion
            #endregion
            #region question2
            #region section a
            // All fields are public, so anyone can modify them directly
            // There is no validation to prevent invalid values
            // The data is not protected from accidental modification
            #endregion
            #region section b
            // Some variable they need Private fields protect the internal data

            #endregion
            #endregion
            #endregion
            #region part_2
         

                DeliveryCenter center = new DeliveryCenter();

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                    Console.Write("Tracking Code: ");
                    string code = Console.ReadLine();

                    Console.Write("Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Weight: ");
                    decimal weight = decimal.Parse(Console.ReadLine());

                    Console.Write("Delivery Fee: ");
                    decimal fee = decimal.Parse(Console.ReadLine());

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Street: ");
                    string street = Console.ReadLine();

                    Console.Write("Building Number: ");
                    int buildingNumber = int.Parse(Console.ReadLine());

                    DeliveryAddress address =
                        new DeliveryAddress(city, street, buildingNumber);

                    Shipment shipment = new Shipment(
                        code,
                        description,
                        weight,
                        fee,
                        address
                    );

                    bool added = center.AddShipment(shipment);

                    if (added)
                        Console.WriteLine("\nShipment added successfully.");
                    else
                        Console.WriteLine("\nDelivery Center is full.");
                }

                Console.WriteLine("\n========== All Shipments ==========");

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"\nShipment {i + 1}");

                    Shipment shipment = center[i];

                    shipment.PrintShipment();
                }

                Console.Write("\nEnter a tracking code to search: ");

                string searchCode = Console.ReadLine();

                Shipment found = center[searchCode];

                if (!string.IsNullOrWhiteSpace(found.TrackingCode))
                {
                    Console.WriteLine("\nShipment Found:");

                    Console.WriteLine(
                        $"Shipment found: {found.TrackingCode} - {found.Description}"
                    );
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                Console.WriteLine("\n--- Struct Copy Test ---");

                DeliveryAddress originalAddress =
                    new DeliveryAddress("Cairo", "Tahrir Street", 15);

                DeliveryAddress copiedAddress = originalAddress;

                copiedAddress.Street = "Makram Ebeid Street";
                copiedAddress.BuildingNumber = 20;

                Console.WriteLine(
                    $"Original Address: {originalAddress.GetFullAddress()}"
                );

                Console.WriteLine(
                    $"Copied Address: {copiedAddress.GetFullAddress()}"
                );
            }
        }
            #endregion
    }
  
