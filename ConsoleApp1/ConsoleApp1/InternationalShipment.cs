using assignment_oop;

namespace ConsoleApp1
{
    internal class InternationalShipment : Shipment_CLass
    {
        public InternationalShipment() {; }
        public InternationalShipment(string TrackingCode,
                string Description,
                int Weight,
                int DeliveryFees,
                DeliveryAddress Destination)
                : base(TrackingCode, Description, Weight, DeliveryFees, Destination)
        {
            CustomFees = 50;
        }



        private string DestinationCountry;
        public string DESTINATIONCOUNTRY
        {
            get
            {
                if ((this.DestinationCountry != "") || (!string.IsNullOrWhiteSpace(this.DestinationCountry)))
                {
                    return this.DestinationCountry;
                }
                else
                {
                    string result = "please enter a vaild country destination";
                    return result;
                }
            }
            set
            {

                this.DestinationCountry = value;

            }
        }
        private decimal CustomFees;
        public decimal CUSTOMFEES
        {
            get
            {
                if (this.CustomFees > 0)
                {
                    return this.CustomFees;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if (this.CustomFees > 0)
                {
                    this.CustomFees = value;
                }
            }
        }
        public override decimal EstimateCost()
        {
            return DeliveryFees + (Weight * 5) + CustomFees;
        }
        public void PrintShipment()
        {
            Console.WriteLine($"\n,tracking code :{TrackingCode},\n Description:{Description} ,\n Weight:{Weight} DeliveryFees: \n,{DeliveryFees} \n ,Estimated Cost: {EstimateCost()} ,CustomFees:{CustomFees}  ,Country: {DestinationCountry}");
        }
    }
}
