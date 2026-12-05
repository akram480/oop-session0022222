using assignment_oop;
namespace ConsoleApp1
{
    internal class ExpressShipment : Shipment_CLass
    {
        public ExpressShipment() { }
        public ExpressShipment(string TrackingCode,
            string Description,
            int Weight,
            int DeliveryFees,
            DeliveryAddress Destination)
            : base(TrackingCode, Description, Weight, DeliveryFees, Destination)
        {

            ExtraFees = 50;

        }



        private decimal ExtraFees;
        public decimal EXTRAFEES
        {
            get
            {
                if (this.ExtraFees > 0)
                {
                    return this.ExtraFees;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if (this.ExtraFees > 0)
                {
                    this.ExtraFees = value;
                }
            }
        }
        public override decimal EstimateCost()
        {
            return DeliveryFees + (Weight * 5) + ExtraFees;
        }
        public void PrintShipment()
        {
            Console.WriteLine($" \n,tracking code :{TrackingCode},\n Description:{Description} ,\n Weight:{Weight} DeliveryFees: \n,{DeliveryFees} \n, ExtraFees:{ExtraFees},EstimatedCost:{EstimateCost()}");
        }
    }
}