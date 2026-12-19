namespace C50_GSat_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1 : Theoretical
            #region Question 1
            /*
             * a) What is the difference between Method Overloading and Method Overriding?
             * => Method Overloading : same name with different parameters and behavior | static polymorphism
             *    Method Overriding : it is overriding a virtual method to change its implementation | dynamic polymorphism
             * 
             * b) What is the difference between Static Binding and Dynamic Binding?
             * => Static Binding : occures in compile-time
             *    Dynamic Binding : occures in run-time
             */
            #endregion

            #region Question 2
            /*
             * a) What is the purpose of the sealed keyword when applied to a class?
             * => protect logic by preventing inheritance
             * 
             * b) What is the difference between a sealed class and a sealed method?
             * => sealed class won't get inherited, and sealed method won't get overridden
             * 
             * c) Can a sealed method be overridden? Why?
             * => No, because "sealed" prevent overriding
             */
            #endregion
            #endregion

            #region Part 2 : Practical
            DeliveryAddress address = new DeliveryAddress
            {
                city = "Cairo",
                street = "Tahrir",
                buildingNumber = 12
            };

            Driver driver = new Driver()
            {
                DriverId = 3215,
                FullName = "Ahmed Ali",
                PhoneNumber = "+201012345678"
            };

            DeliveryCenter center = new DeliveryCenter(driver);

            StandardShipment standard = new StandardShipment(
                "sh-101",
                "Laptop",
                2m,
                10m,
                address);

            ExpressShipment express = new ExpressShipment(
                "sh-102",
                "Laptop",
                2m,
                10m,
                address,
                1m);

            InternationalShipment international = new InternationalShipment(
                "sh-103",
                "Headphones",
                0.15m,
                100m,
                address,
                10m,
                "Egypt");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            standard.UpdateWeight(0.43m);
            express.UpdateWeight(0.25m, 0.1m);

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);

            Shipment[] shipments = new Shipment[3];

            shipments[0] = standard;
            shipments[1] = express;
            shipments[2] = international;

            for(int i = 0; i < shipments.Length; i++)
            {
                shipments[i].PrintShipment();
            }

            /*
             * sealed clas cant be inherited, sealed method cant be overridden
             */


            #endregion
        }
    }

    #region Part 2 : Practical
    public struct DeliveryAddress
    {
        internal string city;
        internal string street;
        internal int buildingNumber;

        internal DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }

        internal string GetFullAdress()
        {
            return $"City: {city} | Street: {street} | Building Number: {buildingNumber}";
        }
    }

    public class Shipment
    {
        string? trackingCode;
        string? description;
        decimal weight;
        decimal deliveryFee;
        DeliveryAddress destination;

        public DeliveryAddress Destination
        {
            get => destination; set => destination = value;
        }

        public string TrackingCode
        {
            get => trackingCode!;
            set
            {
                if (value is not null && value != " " && value != string.Empty)
                    trackingCode = value;
            }
        }

        public string Description
        {
            get => description!;
            set
            {
                if (value is not null && value != " " && value != string.Empty)
                    description = value;
            }
        }

        public decimal Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFee;
            set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50m;
            Destination = default!;
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee;

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {destination.GetFullAdress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        
        public void UpdateWeight(decimal shipmentWeight) => Weight = shipmentWeight;

        public void UpdateWeight(decimal shipmentWeight, decimal extraPackingWeight) => Weight = shipmentWeight + extraPackingWeight;






    }

    sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode) : base(trackingCode)
        {
        }
    }

    class DeliveryCenter
    {
        private const int SHIPMENT_MAX_SIZE = 20;
        public string? centerName;

        private Shipment[] Shipment;
        private int size;
        private Driver driver;

        public Driver Driver
        {
            get => driver;
            set
            {
                if (value is not null)
                {
                    driver = value;
                }
            }
        }
        public int Size
        {
            get
            {
                return size;
            }
            set
            {
                if (value > 0 && value <= SHIPMENT_MAX_SIZE)
                    size = value;
            }
        }
        public DeliveryCenter(Driver driver) : this()
        {
            Driver = driver;
        }
        public DeliveryCenter(int size)
        {
            Size = size;
            Shipment = new Shipment[this.size];
        }

        public DeliveryCenter()
        {
            Shipment = new Shipment[SHIPMENT_MAX_SIZE];
        }

        public Shipment this[int position]
        {
            get
            {
                if (position >= 0 && position < Shipment.Length)
                    return Shipment[position];
                else
                    return default!;
            }
            set
            {
                if (position >= 0 && position < Shipment.Length)
                    Shipment[position] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment item in Shipment)
                {
                    if (item.TrackingCode == trackingCode)
                    {
                        return item;
                    }
                }
                return default!;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < Shipment.Length; i++)
            {
                if (Shipment[i] == null)
                {
                    Shipment[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < Shipment.Length; i++)
            {
                if (Shipment[i].TrackingCode == trackingCode)
                {
                    Shipment[i] = null!;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < Shipment.Length; i++)
            {
                Shipment[i]?.PrintShipment();
            }
        }
    }

    class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }

    class ExpressShipment : Shipment
    {
        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal ExtraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            extraFee = ExtraFee;
        }



        private decimal extraFee;

        public decimal ExtraFee
        {
            get => extraFee;
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + extraFee;

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }
    }

    class InternationalShipment : Shipment
    {

        private string? destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get => destinationCountry!;
            set
            {
                if (value is not null && value != string.Empty && value != " ")
                {
                    destinationCountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + customsFee;

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
        }


        public virtual void GenerateCustomsReport()
        {

        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal CustomsFee,
            string DestinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            destinationCountry = DestinationCountry;
            customsFee = CustomsFee;
        }
    }
    
    class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, 
            string description, 
            decimal weight, 
            decimal deliveryFee, 
            DeliveryAddress destination, 
            decimal CustomsFee, string DestinationCountry) : base(trackingCode, description, weight, deliveryFee, destination, CustomsFee, DestinationCountry)
        {
        }

        public sealed override void GenerateCustomsReport()
        {

        }
    }

    class Driver
    {
        int driverId;
        string? fullName;
        string? phoneNumber;

        public int DriverId
        {
            get => driverId;
            set => driverId = value;
        }
        public string FullName
        {
            get => fullName!;
            set => fullName = value;
        }
        public string PhoneNumber
        {
            get => phoneNumber!;
            set => phoneNumber = value;
        }
    }

    static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }



    #endregion
}
