namespace C50_GSat_OOP02
{
    // StandardShipment has no extra properties.
    // It uses the cost formula of Shipment: DeliveryFee + (Weight x 5).
    public class StandardShipment : Shipment
    {
        // Constructor chaining: base(...) initializes all the inherited members.
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType
        {
            get { return "Standard Shipment"; }
        }
    }
}
