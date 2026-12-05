namespace assignment_oop
{
    public struct DeliveryAddress

    {
        private string city;
        private string street;
        private int BulidingNumber;
        public DeliveryAddress()
        {
            city = "cairo";
            street = "makram ebeid";
            BulidingNumber = 3;
        }
        public string STREET
        {

            get
            { return street; }
            set
            {
                this.street = value
                ;
            }
        }
        public string CITY
        {
            set
            {
                this.city = value;
            }
            get { return city; }
        }
        public int BN
        {
            get
            {

                return BulidingNumber;
                ;
            }
            set
            {
                this.BulidingNumber = value;
            }
        }
        public string GetFullAddress()
        {

            return $"{city},{street},{BulidingNumber}";
        }
    }
}