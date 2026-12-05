namespace assignment_oop
{
    public class Shipment_CLass
    {
        protected string TrackingCode;
        protected string Description;
        protected int Weight;
        protected int DeliveryFees;
        protected DeliveryAddress Destination;
        public Shipment_CLass()
        {       //for tc
            TrackingCode = "Unknown";
            Description = "Unknown";
            Weight = 1;
            DeliveryFees = 50;
            Destination = default;
            if (string.IsNullOrWhiteSpace(this.TrackingCode))
            {

                Console.WriteLine("Invalid tracking code");
            }
            //for descripition
            if (string.IsNullOrWhiteSpace(this.Description))
            {

                Console.WriteLine("Invalid description");
            }
            else
            {
                Description = "Unknown";
            }


            //weight
            if (this.Weight < 0)
            {
                Console.WriteLine("Invalid weight value");
            }
            else
            {
                Weight = 1;
            }
            //delivery fees

            if (this.DeliveryFees < 0)
            {
                Console.WriteLine("Invalid deliveryfees value");
            }
            else { DeliveryFees = 50; }


            Destination = default;
        }
        public string TRACKINGCODE
        {

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid tracking code");
                }
                else
                {
                    this.TrackingCode = value;
                }
            }
            get
            {
                if (string.IsNullOrWhiteSpace(this.TrackingCode))

                {
                    Console.WriteLine("Invalid tracking code");
                    return string.Empty;
                }
                else
                {
                    return this.TrackingCode;
                }
            }
        }


        public string DESCRIPTION
        {

            set
            {
                if (string.IsNullOrWhiteSpace(this.Description))
                {
                    Console.WriteLine("Invalid Description");
                }
                else
                {
                    this.Description = value;
                }
            }
            get
            {
                if (string.IsNullOrWhiteSpace(this.Description))

                {
                    Console.WriteLine("Invalid Description");
                    return string.Empty;
                }
                else
                {
                    return this.Description;
                }
            }
        }
        public int WEIGHT
        {

            set
            {
                if (this.Weight < 0)
                {
                    Console.WriteLine("Invalid weight value");
                }
                else
                {
                    this.Weight = value;
                }
            }
            get
            {
                if (this.Weight < 0)

                {
                    Console.WriteLine("Invaild weight");
                    return 0;
                }
                else
                {
                    return this.Weight;
                }
            }
        }
        public int DELIVERYFEES
        {
            private set
            {
                if (this.DeliveryFees < 0)
                {
                    Console.WriteLine("Invalid deliveryfees value");
                }
                else
                {
                    this.DeliveryFees = value;
                }
            }
            get
            {
                if (this.DeliveryFees < 0)

                {
                    Console.WriteLine("Invalid deliveryfees value");
                    return 0;
                }
                else
                {
                    return this.DeliveryFees;
                }
            }
        }





        public virtual decimal EstimateCost()
        {

            return DeliveryFees + (Weight * 5);


        }
        public Shipment_CLass(string TrackingCode, string Description, int Weight, int DeliveryFees, DeliveryAddress destination)
        {
            TrackingCode = "unknown";
            Weight = 15;
            DeliveryFees = 34;
            Description = "mkmkmk";

            destination = default;
        }
        decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee < 0)
            {
                return 0;
            }
            else
            {
                return newFee;
            }
        }
        public void PrintShipment()
        {



            Console.WriteLine($"\n,tracking code :{TrackingCode},\n Description:{Description} ,\n Weight:{Weight} DeliveryFees: \n,{DeliveryFees} \n ,Estimated Cost: {EstimateCost()}");
        }
    }

}
