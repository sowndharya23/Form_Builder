using System.Diagnostics.Metrics;

namespace FormBuilder.Base
{
    public class EmailControl : FormControlBase
    {
        public EmailControl()
        {
            Type = "EmailControl";
            Label = "Email";
        }
        public string DefaultValue { get; set; } = string.Empty;
        public string EmailPlaceholder { get; set; } = "Enter your Email";
    }
}
