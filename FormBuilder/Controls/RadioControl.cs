namespace FormBuilder.Base
{
    public class RadioControl : FormControlBase
    {
        public RadioControl()
        {
            Type = "RadioControl";
            Label = "Radio";
            Options = new List<string>();
        }

        public string DefaultValue { get; set; }
        public List<string> Options { get; set; }
    }
}