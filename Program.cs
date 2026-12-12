namespace assignment_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //theotical part
            #region theoretical part  
            #region q 01
            /* a- For reference type: the reference is copied, so both variables point to the same object in memory.
             *    For value type: a copy of the actual data is made into the new variable.
               b- No, only copies the reference, not the object itself.
               c- Copying a reference: creates another pointer to the same object in memory.
                  Copying an object: creates a separate object instance with its own data.*/
            #endregion

            #region q 02
            /* a- shallow copy : create new object and copies all value type fields and references to the same objects for reference type fields.
               b- deep copy : create new object and copies all value type fields and creates new objects for nested/reference-type fields.
               c- shallow copy point to the same nested reference-type objects in memory.
               d- create New independent instances of those reference-type members for the copied object.
               e- when I want to create a modified draft of the class without accidentally changing its original reference type fields */
            #endregion

            #region q 03 
            /* a- static field belongs to the class itself and is shared across all instances, because every object gets its own separate copy.
             * b- A static method belongs to the class and can be called without creating an object, No it can't access instance members directly, because it doesn't have a reference to a specific object instance.
             * c- A static constructor is a special parameterless constructor used to initialize static data, and it is called automatically before any static members are accessed or any instances are created. 
               d- A static class is a class that can contain only static members and cannot be inherited, No I cannot create an object from it. */

            #endregion

            #region q 04 
            /* a- An extension method is a static method that allows you to "add" new methods to an existing class.
               b- this keyword 
               c- It must be declared as a static method inside a top-level static class.
               d- No. Because an extension method is defined outside the target class, so it can access the public and internal members only. */
            #endregion

            #region q 05    
            /* a- A partial class is a class whose definition is split across two or more.cs files using the partial keyword. 
               b- allowing multiple developers to work on different parts of the same class simultaneously without merge conflicts, Better organization for large classes.
               c- A partial method is a method declared in one part of a partial class sing the partial keyword, where its actual implementation created in another part of the same class.
               d- the compiler completely removes both the method declaration and all calls to it at compile time. */
            #endregion

            #endregion

            // practical part
            #region run the program

            DeliveryCenter deliveryCenter = new DeliveryCenter("Main Center");
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("Smart Delivery Management System");
            Console.WriteLine("-----------------------------------------");

            StandardShipment standardShipment = new StandardShipment("STD123", "Standard Package", 2.5m, 50m, new DeliveryAddress("123 Main St", "Cairo", 10), "Delivered");
            ExpressShipment expressShipment = new ExpressShipment("EXP456", "Express Package", 1.5m, 100m, new DeliveryAddress("456 Oak Ave", "Alexandria", 20), 10m, "Ready");
            InternationalShipment internationalShipment = new InternationalShipment("INT789", "International Package", 3.0m, 150m, new DeliveryAddress("789 Elm St", "Giza", 30), "USA", 20m, "Delivered");
            Console.WriteLine("Creating Shipments...");
            Console.WriteLine("---------------------------------------\n");

            deliveryCenter.AddShipment(standardShipment);
            Console.WriteLine("Standard Shipment Created \n");
            deliveryCenter.AddShipment(expressShipment);
            Console.WriteLine("Express Shipment Created \n");
            deliveryCenter.AddShipment(internationalShipment);
            Console.WriteLine("International Shipment Created \n");

            deliveryCenter.PrintAllShipments();
            //Console.WriteLine("---------------------------------------");

            //DeliveryReport report = new DeliveryReport();

            //Console.WriteLine("Tracking Status");
            //Console.WriteLine();
            //report.PrintShipment(standardShipment);
            //report.PrintShipment(expressShipment);
            //report.PrintShipment(internationalShipment);

            //Console.WriteLine();

            //Console.WriteLine("Insurance");
            //Console.WriteLine();
            //report.PrintInsurance(standardShipment);
            //report.PrintInsurance(expressShipment);
            //report.PrintInsurance(internationalShipment);

            //Console.WriteLine("");
            //ITrackable[] trackable = { standardShipment, expressShipment, internationalShipment };
            //Console.WriteLine("Tracking Status");
            //Console.WriteLine();
            //foreach (ITrackable i in trackable)
            //{
            //    Console.WriteLine(i.GetTrackingStatus());

            //}
            //IInsurable[] insurable = { standardShipment, expressShipment, internationalShipment };
            //Console.WriteLine("Insurance");
            //Console.WriteLine();
            //foreach (IInsurable j in insurable)
            //{
            //    j.CalculateInsurance();

            //}

            #region Q 01
            Console.WriteLine("--------------------------");
            Console.WriteLine("Object Copying");
            Console.WriteLine("--------------------------");

            Shipment shipment1 = new StandardShipment("STD123", "Standard Package", 2.5m, 50m, new DeliveryAddress("123 Main St", "Cairo", 10), "Delivered");
            Shipment assigned = shipment1;
            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {assigned.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, assigned)}");

            //// Actual copy
            Shipment copied = shipment1.CopyShipment();
            Console.WriteLine($"\nCopied Shipment : {copied.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, copied)}");   // False

            #endregion

            #region Q 02
            Console.WriteLine("--------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("--------------------------");

            Shipment shallow = shipment1.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.street}");
            Console.WriteLine($"Copied Shipment Address : {shallow.Destination.street}");

            Console.WriteLine("\nChanging copied shipment address\n");

            shallow.Destination.street = "New Street";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.street}");
            Console.WriteLine($"Copied Shipment Address : {shallow.Destination.street}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallow.Destination)}");


            #endregion

            #region Q 03
            Console.WriteLine("--------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("--------------------------");

            Shipment deep = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {deep.Destination.city}");

            deep.destination.city = "Giza";
            Console.WriteLine("\nChanging copied shipment address..\n");
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {deep.Destination.city}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deep.Destination)}");
            #endregion

            #region Q 08

            Console.WriteLine("-------------------------");
            Console.WriteLine("Extension Methods");
            Console.WriteLine("-------------------------");
            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{standardShipment.TrackingCode} is delivered: {ShipmentExtensions.IsDelivered(standardShipment)}");
            // Console.WriteLine($"{expressShipment.TrackingCode} is delivered: {ShipmentExtensions.IsDelivered(expressShipment)}");
            Console.WriteLine($"{internationalShipment.TrackingCode} is delivered: {ShipmentExtensions.IsDelivered(internationalShipment)}");
            #endregion

            Console.WriteLine("--------------------------");
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            #region Q 04
            Shipment shipment2 = new ExpressShipment("EXP456", "Express Package", 1.5m, 100m, new DeliveryAddress("456 Oak Ave", "Alexandria", 20), 10m, "Ready");
            Shipment shipment3 = new InternationalShipment("INT789", "International Package", 3.0m, 150m, new DeliveryAddress("789 Elm St", "Giza", 30), "USA", 20m, "Delivered");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}\n");
            #endregion

            shipment1.UpdateTrackingStatus();

            //string stat = shipment2.GetTrackingStatus();
            //Console.WriteLine();
            //Console.WriteLine($"Shipment {shipment2.TrackingCode} status: {stat}");
            //Console.WriteLine();
            Console.WriteLine("Assignment Completed");
            #endregion

        }

    }

}
