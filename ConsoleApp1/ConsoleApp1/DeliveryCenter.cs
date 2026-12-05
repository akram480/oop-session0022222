using assignment_oop;
using System.Text.RegularExpressions;

namespace ConsoleApp1
{

    public class Delivery_Center
    {
        private string CenterName;
        public string CENTERNAME
        {
            get
            {
                if ((this.CenterName != "") || (!string.IsNullOrWhiteSpace(this.CenterName)))
                {
                    return this.CenterName;
                }
                else
                {
                    string result = "please enter a vaild country destination";
                    return result;
                }
            }
            set
            {

                this.CenterName = value;

            }
        }
        private Shipment_CLass[] shipment = new Shipment_CLass[20];

        public Shipment_CLass this[int index]
        {
            get
            {
                if (index >= 0 && index < shipment.Length)
                {
                    return shipment[index];
                }
                else
                {
                    Console.WriteLine("Invalid index value");
                    return null;
                }
            }
            set
            {
                if (index >= 0 && index < shipment.Length)
                {
                    shipment[index] = value;
                }
                else
                {
                    Console.WriteLine("Invalid index value");
                }
            }
        }
        public Shipment_CLass this[string trackingcode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingcode) ||
                    !Regex.IsMatch(trackingcode, @"^[a-zA-Z0-9]+$"))
                {
                    Console.WriteLine("Invalid tracking code");
                    return null;
                }
                for (int i = 0; i < shipment.Length; i++)
                {
                    if (shipment[i] != null &&
                        shipment[i].TRACKINGCODE == trackingcode)
                    {
                        Console.WriteLine("shipment found");
                        return shipment[i];

                    }
                    if (shipment[i].TRACKINGCODE != trackingcode)
                    {
                        Console.WriteLine("no matched tracking code");
                        return null;
                    }
                }

                Console.WriteLine("Shipment not found");
                return null;
            }
            set
            {
                for (int i = 0; i < shipment.Length; i++)
                {
                    if (shipment[i] != null &&
                        shipment[i].TRACKINGCODE == trackingcode)
                    {
                        shipment[i] = value;
                        shipment[i].PrintShipment();
                    }
                }

                Console.WriteLine("Shipment not found");
            }
        }
        public bool AddShipment(Shipment_CLass newShipment)
        {
            for (int i = 0; i < shipment.Length; i++)
            {
                if (shipment[i] == null)
                {
                    shipment[i] = newShipment;
                    newShipment.TRACKINGCODE = $"SH0{i + 1}";
                    return true;
                }
            }

            return false;
        }
        public bool RemoveShipment(string TrackingCode)
        {
            for (int i = 0; i < shipment.Length; i++)
            {
                if (shipment[i] != null &&
                    shipment[i].TRACKINGCODE == TrackingCode)
                {
                    // Shifts remaining shipments to the left
                    for (int j = i; j < shipment.Length - 1; j++)
                    {
                        shipment[j] = shipment[j + 1];
                    }

                    // Clear the last position
                    shipment[shipment.Length - 1] = null;

                    Console.WriteLine("Shipment removed successfully");

                    return true;
                }
            }

            return false;
        }
        public void PrintALLShipment()
        {

            for (int i = 0; i < shipment.Length; i++)
            {
                if (shipment[i] != null)
                {
                    shipment[i].PrintShipment();
                }

            }
        }
    }
}