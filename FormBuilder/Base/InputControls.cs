namespace FormBuilder.Base
{
    public class InputControls
    {
        public InputControls(string label, string iconClass, string type)
        {
            Label = label;
            IconClass = iconClass;
            Type = type;
        }

        public string Label { get; set; }
        public string IconClass { get; set; }
        public string Type { get; set; }

        public static List<InputItems> Categories { get; } = new List<InputItems>
        {
            new InputItems("Basic Info", new List<InputControls>
            {
                new InputControls("Name", "oi-person", "NameControl"),
                new InputControls("Address", "oi-home", "AddressControl"),
                new InputControls("Phone", "oi-phone", "PhoneControl"),
                new InputControls("Email", "oi-envelope-closed", "EmailControl")
            }),

            new InputItems("Text Input", new List<InputControls>
            {
                new InputControls("Single Line", "oi-text", "TextControl"),
                new InputControls("Multi Line", "oi-pencil", "TextAreaControl")
            }),

            new InputItems("CHOICES", new List<InputControls>
            {
                new InputControls("Dropdown", "oi-chevron-bottom", "DropdownControl"),
                new InputControls("Radio Buttons", "oi-list", "RadioControl"),
                new InputControls("Checkboxes", "oi-check", "CheckboxControl")
            }),

            //new InputItems("Layout", new List<InputControls>
            //{
            //    new InputControls("2 Columns", "oi-columns", "ColumnControl2"),
            //    new InputControls("3 Columns", "oi-columns", "ColumnControl3")
            //})
        };
    }
}