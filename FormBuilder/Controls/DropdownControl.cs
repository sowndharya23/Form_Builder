namespace FormBuilder.Base
{
    public class DropdownControl : FormControlBase
    {
        public DropdownControl()
        {
            Type = "DropdownControl";
            Label = "Dropdown";
            Options = new List<string>();
        }

        public List<string> Options { get; set; }
    }
}