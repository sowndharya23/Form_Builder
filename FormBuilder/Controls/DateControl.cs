namespace FormBuilder.Base
{
    public class DateControl : FormControlBase
    {
        public DateControl()
        {
            // The Label is now set by the drag-and-drop handler
        }
        public string DefaultValue { get; set; } = string.Empty;
    }
}
