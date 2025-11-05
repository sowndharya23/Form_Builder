namespace FormBuilder.Base
{
    public class TextAreaControl : FormControlBase
    {
        public TextAreaControl()
        {
            // The Label is now set by the drag-and-drop handler
        }
        public  string Type => "textAreaControl";
        public string DefaultValue { get; set; } = string.Empty;
    }
}
