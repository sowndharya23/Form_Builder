namespace FormBuilder.Base
{
    public class CheckboxControl : FormControlBase
    {
        public CheckboxControl()
        {
            Type = "CheckboxControl";
            Label = "Checkbox";
           
        }

        public List<CheckboxOption> Options { get; set; } = new List<CheckboxOption>();
    }

    public class CheckboxOption
    {
        public string Value { get; set; } 
        public bool IsVisible { get; set; } = true;
    }
}