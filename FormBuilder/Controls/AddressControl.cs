namespace FormBuilder.Base
{
    public class AddressControl : FormControlBase
    {
        public bool ShowStreetAddress { get; set; } = true;
        public string StreetAddressLabel { get; set; } = "Street Address";
        public string StreetAddressPlaceholder { get; set; } = "Enter street address";
        public int StreetAddressWidthPx { get; set; } = 950;

        public bool ShowAddressLine2 { get; set; } = true;
        public string AddressLine2Label { get; set; } = "Address Line 2";
        public string AddressLine2Placeholder { get; set; } = "Enter address line 2";
        public int AddressLine2WidthPx { get; set; } = 950;

        public bool ShowCity { get; set; } = true;
        public string CityLabel { get; set; } = "City";
        public string CityPlaceholder { get; set; } = "Enter city";
        public int CityWidthPx { get; set; } = 200;

        public bool ShowState { get; set; } = true;
        public string StateLabel { get; set; } = "State";
        public string StatePlaceholder { get; set; } = "Enter state";
        public int StateWidthPx { get; set; } = 200;

        public bool ShowPostalCode { get; set; } = true;
        public string PostalCodeLabel { get; set; } = "Postal Code";
        public string PostalCodePlaceholder { get; set; } = "Enter postal code";
        public int PostalCodeWidthPx { get; set; } = 150;

        public bool ShowCountry { get; set; } = true;
        public string CountryLabel { get; set; } = "Country";
        public string CountryPlaceholder { get; set; } = "Enter country";
        public int CountryWidthPx { get; set; } = 400;

        public bool ShowElementsLabel { get; set; } = true;

        public AddressControl()
            {
                Type = "AddressControl";
                Label = "Address";
            }
        

    }
   
}
