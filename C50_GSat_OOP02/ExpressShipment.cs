namespace C50_GSat_OOP02
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        // ExtraFee: must be greater than or equal to 0.
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        // Constructor chaining: base(...) initializes all the inherited members.
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        // DeliveryFee + (Weight x 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        public override string ShipmentType
        {
            get { return "Express Shipment"; }
        }

        protected override void PrintExtraInfo()
        {
            PrintLine("Extra Fee", $"{ExtraFee} EGP");
        }
    }
}
