using Newtonsoft.Json;

namespace FormBuilder.Base
{
   
    public abstract class FormControlBase : IFormControl
    {
        public bool Required { get; set; }
        public InputTextCase TextCase { get; set; }
        public int Rows { get; set; }
        public object HeightPx { get; set; }
        public int Order { get; set; }
        public int Id { get; set; }
        public string Label { get; set; } = "Untitled Field";
        public string Description { get; set; } = string.Empty;
        public bool HideFieldLabel { get; set; } = false;
        public bool IsRequired { get; set; } = false;
        public FieldSize FieldSize { get; set; } = FieldSize.Large;
        public string PlaceholderText { get; set; } = string.Empty;
        public string HoverText { get; set; } = string.Empty;
        public InputTextCase InputTextCase { get; set; } = InputTextCase.None;
        public string Type { get; set; } = string.Empty;
        public int WidthPx { get; set; } = 200;
        public bool ShowElementsLabel { get; internal set; }
    }
}
