using assignment_oop;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;
namespace ConsoleApp1
{

    internal class standard_shipment : Shipment_CLass
    {
        public standard_shipment() {; }
        public standard_shipment(
            string TrackingCode,
            string Description,
            int Weight,
            int DeliveryFees,
            DeliveryAddress Destination)
            : base(TrackingCode, Description, Weight, DeliveryFees, Destination)
        {
            {
                this.TrackingCode = TrackingCode;
                this.Description = Description;
                this.Weight = Weight;
                this.DeliveryFees = DeliveryFees;
                this.Destination = Destination;
            }
        }


        public void PrintShipment()
        {
            Console.WriteLine($"\n,tracking code :{TrackingCode},\n Description:{Description} ,\n Weight:{Weight} DeliveryFees: \n,{DeliveryFees} \n ,Estimated Cost: {EstimateCost()}");
        }
    }
}