namespace Assignment._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question01
            /*a) -Method overloading is when we write two methods in the same class with 
                  the same name but different behavior and different (type-number-order) of 
                  parameters.
                 -Method overriding is when we write two methods with the same name and parameters
                  but in different class and different behavior (in inhertance).*/
            /*b) -Static binding is working with the keyword (new) and it uses the refereence
                  information and it occurs during the compile-time.
                 -Dynamic binding is working with the keyword (override) and it uses the 
                  object informaiton and it occurs during the run-time.*/
            #endregion
            #region Question02
            /*a) This class can not be inherited.
              b) Sealed class can not be inherited but,Sealed method can not be overriden.
              c) No,because the keyword sealed prevent overriding the method and stop the 
                 chain of polymorphism.*/
            #endregion
            #endregion
            #region Part02
            //a)
            Driver driver = new Driver();
            //b)
            DeliveryCenter center= new DeliveryCenter();
            //c)
            Console.Write("Driver:");
            driver.DriverName = Console.ReadLine();
            center.Driver= driver;
            //d)
            Console.Write("Enter Tracking Code:");
            string standardTrackingCode = Console.ReadLine();
            Console.Write("Enter Description:");
            string standardDescription = Console.ReadLine();
            Console.Write("Enter Wight:");
            decimal StandardWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Enter Delivery Fee:");
            decimal StandardDeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Enter City:");
            string standardcity = Console.ReadLine();
            Console.Write("Enter Street:");
            string standardStreet = Console.ReadLine();
            Console.Write("Enter Building Number:");
            int standardBuildingNumber = int.Parse(Console.ReadLine());
            StandardShipment standard = new StandardShipment(standardTrackingCode, standardDescription, StandardWeight, StandardDeliveryFee, new DeliveryAddress(standardcity, standardStreet, standardBuildingNumber));
            //e)
            Console.Write("Enter Tracking Code:");
            string ExpressTrackingCode = Console.ReadLine();
            Console.Write("Enter Description:");
            string ExpressDescription = Console.ReadLine();
            Console.Write("Enter Wight:");
            decimal ExpressWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Enter Delivery Fee:");
            decimal ExpressDeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Enter City:");
            string Expresscity = Console.ReadLine();
            Console.Write("Enter Street:");
            string ExpressStreet = Console.ReadLine();
            Console.Write("Enter Buildng Number:");
            int ExpressBuildingNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Extra Fee:");
            decimal ExpressExtraFee = decimal.Parse(Console.ReadLine());
            ExpressShipment express = new ExpressShipment(ExpressTrackingCode, ExpressDescription, StandardWeight, ExpressDeliveryFee, new DeliveryAddress(Expresscity, ExpressStreet, ExpressBuildingNumber), ExpressExtraFee);
            //f)
            Console.Write("Enter Tracking Code:");
            string internationalTrackingCode = Console.ReadLine();
            Console.Write("Enter Description:");
            string internationalDescription = Console.ReadLine();
            Console.Write("Enter Wight:");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Enter Delivery Fee:");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Enter City:");
            string internationalcity = Console.ReadLine();
            Console.Write("Enter Street:");
            string internationalStreet = Console.ReadLine();
            Console.Write("Enter Buildng Number:");
            int internationalBuildingNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Destination Country:");
            string destination = Console.ReadLine();
            Console.Write("Enter Customs Fee:");
            decimal customsFee = decimal.Parse(Console.ReadLine());
            InternationalShipment international = new InternationalShipment(internationalTrackingCode, internationalDescription, internationalWeight, internationalDeliveryFee, new(internationalcity, internationalStreet, internationalBuildingNumber), destination, customsFee);
            //g)
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            //h)
            center.PrintAllShipments();
            //i)
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);
            //j)
            Console.WriteLine("Original weight:"+standard.Weight);
            standard.UpDateWeight(7);
            Console.WriteLine("Weight after updating:"+standard.Weight);
            standard.UpDateWeight(7,1.5m);
            Console.WriteLine("Weight after updating and packing:"+standard.Weight);
            //k)
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment shipment in shipments)
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
            }
            //l)
            /*1-CompletedShipment is a sealed class so if I tried to create a class that 
              inherites from CompletedShipment the compiler will give me an error.
              2-The sealed method GenerateCustomsReport() in the class  PriorityInternationalShipment
              cannot be overriden in any sub class .So if I tried to create a class that inherites
              from PriorityInternationalShipment and then try to override the method GenerateCustomsReport()
              the compiler will geve me an error.*/
            #endregion
        }
    }
}
