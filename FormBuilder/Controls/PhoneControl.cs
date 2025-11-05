namespace FormBuilder.Base
{
    public class PhoneControl : FormControlBase
    {
        public PhoneControl()
        {
            Type = "PhoneControl";
            Label = "Phone Number";
        }
        public string DefaultValue { get; set; } = "";
        public string PhonePlaceholdeholder { get; set; } = "Enter your phone number";
        public bool ShowCountryCode { get; set; } = false;
    }
}
