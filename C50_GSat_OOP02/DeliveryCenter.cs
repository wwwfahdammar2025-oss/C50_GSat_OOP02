namespace C50_GSat_OOP02
{
    // DeliveryCenter is now a class. It stores up to 20 shipments in a private array.
    // A free position holds null (the default value of a class).
    public class DeliveryCenter
    {
        private const int MaxShipments = 20;

        private readonly Shipment?[] _shipments = new Shipment?[MaxShipments];

        private string _centerName = "Unknown";

        // CenterName: cannot be null, empty, or whitespace.
        public string CenterName
        {
            get { return _centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _centerName = value;
            }
        }

        // Integer indexer: returns or replaces the shipment at the given position.
        // Invalid index: the getter returns null, the setter does nothing.
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;

                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _shipments.Length)
                    return;

                _shipments[index] = value;
            }
        }

        // String indexer: returns the first shipment with the matching tracking code,
        // or null if no shipment is found.
        public Shipment? this[string trackingCode]
        {
            get
            {
                int index = FindIndex(trackingCode);

                if (index == -1)
                    return null;

                return _shipments[index];
            }
        }

        // AddShipment: adds the shipment to the first available position.
        // Returns true if added, or false if the delivery center is full.
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        // RemoveShipment: removes the shipment with the given tracking code.
        // Returns true if it was found and removed, otherwise false.
        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndex(trackingCode);

            if (index == -1)
                return false;

            _shipments[index] = null;
            return true;
        }

        // PrintAllShipments: prints all the stored shipments.
        public void PrintAllShipments()
        {
            bool hasShipments = false;

            foreach (Shipment? shipment in _shipments)
            {
                // Skip free positions (including the positions of removed shipments).
                if (shipment == null)
                    continue;

                shipment.PrintShipment();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine();

                hasShipments = true;
            }

            if (!hasShipments)
                Console.WriteLine("There are no shipments.");
        }

        // Returns the position of the first shipment with this tracking code, or -1 if not found.
        private int FindIndex(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return -1;

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];

                if (shipment != null && shipment.TrackingCode == trackingCode)
                    return i;
            }

            return -1;
        }
    }
}
