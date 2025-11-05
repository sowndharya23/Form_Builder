namespace FormBuilder.Base
{
    public class TextControl : FormControlBase
    {
        public TextControl()
        {
            Type = "TextControl";
            Label = "SingleLine";
        }
        public string DefaultValue { get; set; } = string.Empty;
        public int MaxLength { get; set; } = 255;
        
    }
}
