namespace FormBuilder.Base
{
    public class NameControl : FormControlBase
    {
        public NameControl()
        {
            Type = "NameControl";
            Label = "Name";
        }

        public bool ShowFirstName { get; set; } = true;
        public bool ShowMiddleName { get; set; } = false;
        public bool ShowLastName { get; set; } = true;
        public bool TitleMandatory { get; set; } = false;
        public bool FirstNameMandatory { get; set; } = false;
        public bool MiddleNameMandatory { get; set; } = false;
        public bool LastNameMandatory { get; set; } = false;
        public bool ShowElementsLabel { get; set; } = true;

        // Labels
        public string FirstNameLabel { get; set; } = "First Name";
        public int FirstNameWidthPx { get; set; } = 400;
        public string MiddleNameLabel { get; set; } = "Middle Name";
        public int MiddleNameWidthPx { get; set; } = 200;
        public string LastNameLabel { get; set; } = "Last Name";
        public int LastNameWidthPx { get; set; } = 400;

        // Placeholders
        public string FirstNamePlaceholder { get; set; } = "Enter first name";
        public string MiddleNamePlaceholder { get; set; } = "Enter middle name";
        public string LastNamePlaceholder { get; set; } = "Enter last name";
    }



}
