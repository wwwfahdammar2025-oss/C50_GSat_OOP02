namespace C50_GSat_OOP02
{
    // Shipment is now a class (reference type) and the parent of all shipment types.
    // All the validation rules of Assignment 01 are kept.
    public class Shipment
    {
        // Private fields start with valid values, so a shipment is always valid.
        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;

        // TrackingCode: read-only from outside the class (private setter).
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        // Description: read/write property. Cannot be null, empty, or whitespace.
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Weight: read/write property. Must be greater than 0.
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // DeliveryFee: public getter and private setter. Must be greater than 0.
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Destination: public read/write property.
        public DeliveryAddress Destination { get; set; }

        // EstimatedCost: calculated when requested (no field).
        // It is virtual so that the child classes can override it.
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // ShipmentType: the title printed above each shipment. Child classes override it.
        public virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        // First constructor: receives only trackingCode and uses default values.
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Second constructor: receives all the values.
        // The properties reject invalid values, so the default values stay.
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            Destination = destination;
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        // Updates the fee only when newFee is greater than 0.
        public void UpdateDeliveryFee(decimal newFee)
        {
            // The DeliveryFee setter already ignores values that are not greater than 0.
            DeliveryFee = newFee;
        }

        // Prints all shipment information, including the estimated cost.
        public void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();

            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", $"{Weight} KG");
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
            PrintLine("Destination", Destination.GetFullAddress());

            // Child classes print their own extra data here.
            PrintExtraInfo();

            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        // Child classes override this method to print their extra data.
        // It is protected, so only this class and its child classes can use it.
        protected virtual void PrintExtraInfo()
        {
        }

        // Prints one line as "Label : Value" with aligned labels.
        protected static void PrintLine(string label, object value)
        {
            Console.WriteLine($"{label.PadRight(20)}: {value}");
        }
    }
}
