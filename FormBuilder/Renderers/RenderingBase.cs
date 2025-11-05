using FormBuilder.Base;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using System.Diagnostics;

namespace FormBuilder.Renderers
{
    public class RenderingBase
    {
        public string GetFieldSizeClass(FieldSize size) => size switch
        {
            FieldSize.Small => "form-field-wrapper-small",
            FieldSize.Medium => "form-field-wrapper-medium",
            FieldSize.Large => "form-field-wrapper-large",
            _ => "form-field-wrapper-medium"
        };

        public string GetInputTextCaseClass(InputTextCase textCase) => textCase switch
        {
            InputTextCase.Lowercase => "text-lowercase",
            InputTextCase.Uppercase => "text-uppercase",
            InputTextCase.Capitalize => "text-capitalize",
            _ => ""
        };

        public string GetInputType(string controlType)
        {
            return controlType switch
            {
                "Text" => "text",
                "Phone" => "tel",
                "Email" => "email",
                "Website" => "url",
                _ => "text"
            };
        }

        // ===================== Base Form Control Structure =====================
        private void RenderFormControlWrapper(RenderTreeBuilder builder, FormControlBase control,
            string fieldSizeClass, bool showLabel, RenderFragment content, string additionalClass = "")
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", $"form-control-container {additionalClass}".Trim());

            // Render label if needed
            if (showLabel && !string.IsNullOrEmpty(control.Label))
            {
                builder.OpenElement(2, "label");
                builder.AddAttribute(3, "for", control.Label);
                builder.AddAttribute(4, "class", "form-label");
                builder.AddContent(5, control.Label);
                if (control.Required)
                {
                    builder.OpenElement(6, "span");
                    builder.AddAttribute(7, "class", "text-danger");
                    builder.AddContent(8, " *");
                    builder.CloseElement();
                }
                builder.CloseElement();
            }

            // Render control content
            builder.OpenElement(9, "div");
            builder.AddAttribute(10, "class", $"control-content-wrapper {fieldSizeClass}");
            builder.AddContent(11, content);
            builder.CloseElement();

            builder.CloseElement();
        }

        // ===================== Input Control =====================
        public void RenderInputControl(RenderTreeBuilder builder, FormControlBase control,
            string cssClass, string fieldSizeClass,
            Func<string, string> getValue, Action<string, string> setValue)
        {
            string key = control.Label;
            string currentValue = getValue(key);
            Debug.WriteLine($"Input Control - Key: {key}, Value: {currentValue}");

            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "input");
                innerBuilder.AddAttribute(1, "id", key);
                innerBuilder.AddAttribute(2, "type", GetInputType(control.Type));
                innerBuilder.AddAttribute(3, "class", $"form-control {cssClass} {GetInputTextCaseClass(control.TextCase)}");
                innerBuilder.AddAttribute(4, "placeholder", control.PlaceholderText);
                innerBuilder.AddAttribute(5, "value", currentValue);
                innerBuilder.AddAttribute(6, "required", control.Required);
                innerBuilder.AddAttribute(7, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                    e => {
                        var newValue = e.Value?.ToString() ?? "";
                        Debug.WriteLine($"Input Control - Setting Key: {key}, Value: {newValue}");
                        setValue(key, newValue);
                    }));
                innerBuilder.AddAttribute(8, "style", $"width:{control.WidthPx}px;");
                innerBuilder.CloseElement();
            });
        }

        // ===================== Name Control =====================
        public void RenderNameControl(RenderTreeBuilder builder, NameControl control, string fieldSizeClass,
            Func<string, string> getValue, Action<string, string> setValue)
        {
            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "div");
                innerBuilder.AddAttribute(1, "class", "name-control");

                // First Name
                if (control.ShowFirstName)
                {
                    innerBuilder.OpenElement(2, "div");
                    innerBuilder.AddAttribute(3, "class", "name-field");

                    if (control.ShowElementsLabel)
                    {
                        innerBuilder.OpenElement(4, "label");
                        innerBuilder.AddAttribute(5, "for", $"{control.Label}_FirstName");
                        innerBuilder.AddAttribute(6, "class", "form-label");
                        innerBuilder.AddContent(7, control.FirstNameLabel);
                        innerBuilder.CloseElement();
                    }

                    innerBuilder.OpenElement(8, "input");
                    innerBuilder.AddAttribute(9, "type", "text");
                    innerBuilder.AddAttribute(10, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(11, "placeholder", control.FirstNamePlaceholder);
                    innerBuilder.AddAttribute(12, "id", $"FirstName");
                    innerBuilder.AddAttribute(13, "value", getValue($"FirstName"));
                    innerBuilder.AddAttribute(14, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue($"FirstName", e.Value?.ToString() ?? "")));
                    innerBuilder.AddAttribute(15, "style", $"width:{control.FirstNameWidthPx}px;");
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                // Last Name
                if (control.ShowLastName)
                {
                    innerBuilder.OpenElement(16, "div");
                    innerBuilder.AddAttribute(17, "class", "name-field");

                    if (control.ShowElementsLabel)
                    {
                        innerBuilder.OpenElement(18, "label");
                        innerBuilder.AddAttribute(19, "for", $"{control.Label}_LastName");
                        innerBuilder.AddAttribute(20, "class", "form-label");
                        innerBuilder.AddContent(21, control.LastNameLabel);
                        innerBuilder.CloseElement();
                    }

                    innerBuilder.OpenElement(22, "input");
                    innerBuilder.AddAttribute(23, "type", "text");
                    innerBuilder.AddAttribute(24, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(25, "placeholder", control.LastNamePlaceholder);
                    innerBuilder.AddAttribute(26, "id", $"LastName");
                    innerBuilder.AddAttribute(27, "value", getValue($"LastName"));
                    innerBuilder.AddAttribute(28, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue("LastName", e.Value?.ToString() ?? "")));
                    innerBuilder.AddAttribute(29, "style", $"width:{control.LastNameWidthPx}px;");
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                innerBuilder.CloseElement();
            }, "composite-control");
        }

        // ===================== Address Control =====================
        public void RenderAddressControl(RenderTreeBuilder builder, AddressControl control, string fieldSizeClass,
            Func<string, string> getValue, Action<string, string> setValue)
        {
            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "div");
                innerBuilder.AddAttribute(1, "class", "address-control");

                // Street Address
                if (control.ShowStreetAddress)
                {
                    innerBuilder.OpenElement(2, "div");
                    innerBuilder.AddAttribute(3, "class", "address-field mb-3");

                    innerBuilder.OpenElement(4, "label");
                    innerBuilder.AddAttribute(5, "for", $"StreetAddress");
                    innerBuilder.AddAttribute(6, "class", "form-label fw-bold");
                    innerBuilder.AddContent(7, control.StreetAddressLabel);
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(8, "input");
                    innerBuilder.AddAttribute(9, "type", "text");
                    innerBuilder.AddAttribute(10, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(11, "placeholder", control.StreetAddressPlaceholder);
                    innerBuilder.AddAttribute(12, "id", $"Street");
                    innerBuilder.AddAttribute(13, "value", getValue($"StreetAddress"));
                    innerBuilder.AddAttribute(14, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue($"StreetAddress", e.Value?.ToString() ?? "")));
                    innerBuilder.AddAttribute(15, "style", $"width:{control.StreetAddressWidthPx}px;");
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                // Address Line 2
                if (control.ShowAddressLine2)
                {
                    innerBuilder.OpenElement(16, "div");
                    innerBuilder.AddAttribute(17, "class", "address-field mb-3");

                    innerBuilder.OpenElement(18, "label");
                    innerBuilder.AddAttribute(19, "for", $"AddressLine2");
                    innerBuilder.AddAttribute(20, "class", "form-label");
                    innerBuilder.AddContent(21, control.AddressLine2Label);
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(22, "input");
                    innerBuilder.AddAttribute(23, "type", "text");
                    innerBuilder.AddAttribute(24, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(25, "placeholder", control.AddressLine2Placeholder);
                    innerBuilder.AddAttribute(26, "id", $"AddressLine2");
                    innerBuilder.AddAttribute(27, "value", getValue($"AddressLine2"));
                    innerBuilder.AddAttribute(28, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue($"AddressLine2", e.Value?.ToString() ?? "")));
                    innerBuilder.AddAttribute(29, "style", $"width:{control.AddressLine2WidthPx}px;");
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                // City, State, Postal Code Row
                innerBuilder.OpenElement(30, "div");
                innerBuilder.AddAttribute(31, "class", "address-row row mb-3");

                // City
                if (control.ShowCity)
                {
                    innerBuilder.OpenElement(32, "div");
                    innerBuilder.AddAttribute(33, "class", "col-md-4");

                    innerBuilder.OpenElement(34, "label");
                    innerBuilder.AddAttribute(35, "for", $"City");
                    innerBuilder.AddAttribute(36, "class", "form-label");
                    innerBuilder.AddContent(37, control.CityLabel);
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(38, "input");
                    innerBuilder.AddAttribute(39, "type", "text");
                    innerBuilder.AddAttribute(40, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(41, "placeholder", control.CityPlaceholder);
                    innerBuilder.AddAttribute(42, "id", $"City");
                    innerBuilder.AddAttribute(43, "value", getValue($"City"));
                    innerBuilder.AddAttribute(44, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue($"City", e.Value?.ToString() ?? "")));
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                // State
                if (control.ShowState)
                {
                    innerBuilder.OpenElement(45, "div");
                    innerBuilder.AddAttribute(46, "class", "col-md-4");

                    innerBuilder.OpenElement(47, "label");
                    innerBuilder.AddAttribute(48, "for", $"State");
                    innerBuilder.AddAttribute(49, "class", "form-label");
                    innerBuilder.AddContent(50, control.StateLabel);
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(51, "input");
                    innerBuilder.AddAttribute(52, "type", "text");
                    innerBuilder.AddAttribute(53, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(54, "placeholder", control.StatePlaceholder);
                    innerBuilder.AddAttribute(55, "id", $"State");
                    innerBuilder.AddAttribute(56, "value", getValue($"State"));
                    innerBuilder.AddAttribute(57, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue($"State", e.Value?.ToString() ?? "")));
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                // Postal Code
                if (control.ShowPostalCode)
                {
                    innerBuilder.OpenElement(58, "div");
                    innerBuilder.AddAttribute(59, "class", "col-md-4");

                    innerBuilder.OpenElement(60, "label");
                    innerBuilder.AddAttribute(61, "for", $"PostalCode");
                    innerBuilder.AddAttribute(62, "class", "form-label");
                    innerBuilder.AddContent(63, control.PostalCodeLabel);
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(64, "input");
                    innerBuilder.AddAttribute(65, "type", "text");
                    innerBuilder.AddAttribute(66, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(67, "placeholder", control.PostalCodePlaceholder);
                    innerBuilder.AddAttribute(68, "id", $"PostalCode");
                    innerBuilder.AddAttribute(69, "value", getValue($"PostalCode"));
                    innerBuilder.AddAttribute(70, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue($"PostalCode", e.Value?.ToString() ?? "")));
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                innerBuilder.CloseElement(); // Close address-row

                // Country
                if (control.ShowCountry)
                {
                    innerBuilder.OpenElement(71, "div");
                    innerBuilder.AddAttribute(72, "class", "address-field");

                    innerBuilder.OpenElement(73, "label");
                    innerBuilder.AddAttribute(74, "for", $"Country");
                    innerBuilder.AddAttribute(75, "class", "form-label");
                    innerBuilder.AddContent(76, control.CountryLabel);
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(77, "input");
                    innerBuilder.AddAttribute(78, "type", "text");
                    innerBuilder.AddAttribute(79, "class", $"form-control {fieldSizeClass}");
                    innerBuilder.AddAttribute(80, "placeholder", control.CountryPlaceholder);
                    innerBuilder.AddAttribute(81, "id", $"Country");
                    innerBuilder.AddAttribute(82, "value", getValue($"Country"));
                    innerBuilder.AddAttribute(83, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue($"Country", e.Value?.ToString() ?? "")));
                    innerBuilder.AddAttribute(84, "style", $"width:{control.CountryWidthPx}px;");
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                innerBuilder.CloseElement(); // Close address-control
            }, "composite-control");
        }

        // ===================== Radio Control =====================
        public void RenderRadioControl(RenderTreeBuilder builder, RadioControl control, string fieldSizeClass,
            Func<string, string> getValue, Action<string, string> setValue)
        {
            string key = control.Label;
            string currentValue = getValue(key);

            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "div");
                innerBuilder.AddAttribute(1, "class", "radio-group");

                foreach (var option in control.Options ?? Enumerable.Empty<string>())
                {
                    var radioId = $"{key}_{option.Replace(" ", "_")}";

                    innerBuilder.OpenElement(2, "div");
                    innerBuilder.AddAttribute(3, "class", "form-check");

                    innerBuilder.OpenElement(4, "input");
                    innerBuilder.AddAttribute(5, "type", "radio");
                    innerBuilder.AddAttribute(6, "class", "form-check-input");
                    innerBuilder.AddAttribute(7, "id", radioId);
                    innerBuilder.AddAttribute(8, "name", key);
                    innerBuilder.AddAttribute(9, "value", option);
                    innerBuilder.AddAttribute(10, "checked", currentValue == option);
                    innerBuilder.AddAttribute(11, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => setValue(key, e.Value?.ToString() ?? "")));
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(12, "label");
                    innerBuilder.AddAttribute(13, "class", "form-check-label");
                    innerBuilder.AddAttribute(14, "for", radioId);
                    innerBuilder.AddContent(15, option);
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                innerBuilder.CloseElement();
            });
        }

        // ===================== Dropdown Control =====================
        public void RenderDropdownControl(RenderTreeBuilder builder, DropdownControl control,
            string fieldSizeClass, Func<string, string> getValue, Action<string, string> setValue)
        {
            string key = control.Label;
            string currentValue = getValue(key);

            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "select");
                innerBuilder.AddAttribute(1, "id", key);
                innerBuilder.AddAttribute(2, "class", $"form-control");
                innerBuilder.AddAttribute(3, "required", control.Required);
                innerBuilder.AddAttribute(4, "style", $"width:{control.WidthPx}px;");
                innerBuilder.AddAttribute(5, "value", currentValue);
                innerBuilder.AddAttribute(6, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this,
                    e => setValue(key, e.Value?.ToString() ?? "")));

                // Default option
                innerBuilder.OpenElement(7, "option");
                innerBuilder.AddAttribute(8, "value", "");
                innerBuilder.AddAttribute(9, "selected", string.IsNullOrEmpty(currentValue));
                innerBuilder.AddContent(10, "-- None --");
                innerBuilder.CloseElement();

                foreach (var option in control.Options ?? Enumerable.Empty<string>())
                {
                    innerBuilder.OpenElement(11, "option");
                    innerBuilder.AddAttribute(12, "value", option);
                    innerBuilder.AddAttribute(13, "selected", currentValue == option);
                    innerBuilder.AddContent(14, option);
                    innerBuilder.CloseElement();
                }

                innerBuilder.CloseElement();
            });
        }
        // ===================== Phone Control =====================
        public void RenderPhoneControl(RenderTreeBuilder builder, PhoneControl control, string fieldSizeClass,
            Func<string, string> getValue, Action<string, string> setValue)
        {
            string key = control.Label;
            string currentValue = getValue(key);
            Debug.WriteLine($"Phone Control - Key: {key}, Value: {currentValue}");

            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "input");
                innerBuilder.AddAttribute(1, "type", "tel");
                innerBuilder.AddAttribute(2, "class", $"form-control {fieldSizeClass}");
                innerBuilder.AddAttribute(3, "placeholder", control.PhonePlaceholdeholder);
                innerBuilder.AddAttribute(4, "value", currentValue);
                innerBuilder.AddAttribute(5, "required", control.Required);
                innerBuilder.AddAttribute(6, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                    e => {
                        var newValue = e.Value?.ToString() ?? "";
                        Debug.WriteLine($"Phone Control - Setting Key: {key}, Value: {newValue}");
                        setValue(key, newValue);
                    }));
                innerBuilder.AddAttribute(7, "style", $"width:{control.WidthPx}px;");
                innerBuilder.CloseElement();
            });
        }

        // ===================== Email Control =====================
        public void RenderEmailControl(RenderTreeBuilder builder, EmailControl control, string fieldSizeClass,
            Func<string, string> getValue, Action<string, string> setValue)
        {
            string key = control.Label;
            string currentValue = getValue(key);
            Debug.WriteLine($"Email Control - Key: {key}, Value: {currentValue}");

            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "input");
                innerBuilder.AddAttribute(1, "type", "email");
                innerBuilder.AddAttribute(2, "class", $"form-control {fieldSizeClass}");
                innerBuilder.AddAttribute(3, "placeholder", control?.EmailPlaceholder ?? "");
                innerBuilder.AddAttribute(4, "value", currentValue);
                innerBuilder.AddAttribute(5, "required", control.Required);
                innerBuilder.AddAttribute(6, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                    e => {
                        var newValue = e.Value?.ToString() ?? "";
                        Debug.WriteLine($"Email Control - Setting Key: {key}, Value: {newValue}");
                        setValue(key, newValue);
                    }));
                innerBuilder.AddAttribute(7, "style", $"width:{control.WidthPx}px;");
                innerBuilder.CloseElement();
            });
        }

        // ===================== TextArea Control =====================
        public void RenderTextAreaControl(RenderTreeBuilder builder, FormControlBase control,
            string fieldSizeClass, Func<string, string> getValue, Action<string, string> setValue)
        {
            string key = control.Label;
            string currentValue = getValue(key);
            Debug.WriteLine($"TextArea Control - Key: {key}, Value: {currentValue}");

            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "textarea");
                innerBuilder.AddAttribute(1, "id", key);
                innerBuilder.AddAttribute(2, "class", $"form-control");
                innerBuilder.AddAttribute(3, "placeholder", control.PlaceholderText);
                innerBuilder.AddAttribute(4, "required", control.Required);
                innerBuilder.AddAttribute(5, "rows", control.Rows > 0 ? control.Rows : 3);
                innerBuilder.AddAttribute(6, "value", currentValue);
                innerBuilder.AddAttribute(7, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                    e => {
                        var newValue = e.Value?.ToString() ?? "";
                        Debug.WriteLine($"TextArea Control - Setting Key: {key}, Value: {newValue}");
                        setValue(key, newValue);
                    }));
                innerBuilder.AddAttribute(8, "style", $"width:{control.WidthPx}px; min-height:{control.HeightPx}px;");
                innerBuilder.CloseElement();
            });
        }

        // ===================== Checkbox Control =====================
        public void RenderCheckboxControl(RenderTreeBuilder builder, CheckboxControl control, string fieldSizeClass,
            Func<string, string> getValue, Action<string, string> setValue)
        {
            RenderFormControlWrapper(builder, control, fieldSizeClass, control.ShowElementsLabel, innerBuilder =>
            {
                innerBuilder.OpenElement(0, "div");
                innerBuilder.AddAttribute(1, "class", "checkbox-group");

                foreach (var option in control.Options ?? Enumerable.Empty<CheckboxOption>())
                {
                    // Generate unique key for each checkbox option
                    if (option == null) continue;

                    string optionValue = option.Value ?? "Unlabeled Option";
                    string key = $"{control.Label}_{optionValue.Replace(" ", "_").ToLower()}"; 
                    string currentValue = getValue(key);
                    Debug.WriteLine($"Checkbox Control - Key: {key}, Value: {currentValue}");

                    innerBuilder.OpenElement(2, "div");
                    innerBuilder.AddAttribute(3, "class", "form-check");

                    innerBuilder.OpenElement(4, "input");
                    innerBuilder.AddAttribute(5, "type", "checkbox");
                    innerBuilder.AddAttribute(6, "class", "form-check-input");
                    innerBuilder.AddAttribute(7, "id", key);
                    innerBuilder.AddAttribute(8, "checked", currentValue == "true");
                    innerBuilder.AddAttribute(9, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this,
                        e => {
                            var newValue = (bool)(e.Value ?? false) ? "true" : "false";
                            Debug.WriteLine($"Checkbox Control - Setting Key: {key}, Value: {newValue}");
                            setValue(key, newValue);
                        }));
                    innerBuilder.CloseElement();

                    innerBuilder.OpenElement(10, "label");
                    innerBuilder.AddAttribute(11, "class", "form-check-label");
                    innerBuilder.AddAttribute(12, "for", key);
                    innerBuilder.AddContent(13, option.Value);
                    innerBuilder.CloseElement();

                    innerBuilder.CloseElement();
                }

                innerBuilder.CloseElement();
            });
        }

        // ===================== Column Control =====================
        public void RenderColumnControl(RenderTreeBuilder builder, ColumnControl columnControl,
            Action<int, ColumnControl, DragEventArgs> handleDropInColumn,
            Func<IFormControl, RenderFragment> getControlMarkup,
            Action<IFormControl, int, ColumnControl> handleDeleteControl,
            Action<ColumnControl, int, int, IFormControl, DragEventArgs> handleInnerDragStart)
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", "column-control row");

            for (int i = 0; i < columnControl.ColumnCount; i++)
            {
                int baseSeq = 10 + i * 100;
                builder.OpenElement(baseSeq + 0, "div");
                builder.AddAttribute(baseSeq + 1, "class", $"col-{12 / columnControl.ColumnCount}");
                builder.AddAttribute(baseSeq + 2, "style", "min-height:80px; padding:10px; border:1px dashed #ccc;");

                builder.OpenElement(baseSeq + 3, "div");
                builder.AddAttribute(baseSeq + 4, "class", "drop-target");
                builder.AddAttribute(baseSeq + 5, "ondrop",
                    EventCallback.Factory.Create<DragEventArgs>(this, (e) => handleDropInColumn(i, columnControl, e)));
                builder.AddAttribute(baseSeq + 6, "ondragover",
                    EventCallback.Factory.Create<DragEventArgs>(this, e => { }));
                builder.AddAttribute(baseSeq + 7, "ondragover:preventDefault", true);
                builder.CloseElement();

                if (columnControl.Columns.Count > i)
                {
                    for (int j = 0; j < columnControl.Columns[i].Count; j++)
                    {
                        var ctrl = columnControl.Columns[i][j];
                        int innerSeq = baseSeq + 7 + j * 40;

                        builder.OpenElement(innerSeq + 0, "div");
                        builder.AddAttribute(innerSeq + 1, "class", "drop-target");
                        builder.AddAttribute(innerSeq + 2, "ondrop",
                            EventCallback.Factory.Create<DragEventArgs>(this, (e) => handleDropInColumn(i, columnControl, e)));
                        builder.AddAttribute(innerSeq + 3, "ondragover",
                            EventCallback.Factory.Create<DragEventArgs>(this, e => { }));
                        builder.AddAttribute(innerSeq + 4, "ondragover:preventDefault", true);
                        builder.CloseElement();

                        builder.OpenElement(innerSeq + 5, "div");
                        builder.AddAttribute(innerSeq + 6, "class", "inner-control-wrapper");
                        builder.AddAttribute(innerSeq + 7, "draggable", "true");
                        builder.AddAttribute(innerSeq + 8, "ondragstart",
                            EventCallback.Factory.Create<DragEventArgs>(this, (e) => handleInnerDragStart(columnControl, i, j, ctrl, e)));

                        builder.AddContent(innerSeq + 9, getControlMarkup(ctrl));

                        builder.OpenElement(innerSeq + 10, "button");
                        builder.AddAttribute(innerSeq + 11, "class", "btn btn-sm btn-danger");
                        builder.AddAttribute(innerSeq + 12, "onclick",
                            EventCallback.Factory.Create(this, () => handleDeleteControl(ctrl, i, columnControl)));
                        builder.AddContent(innerSeq + 13, "Delete");
                        builder.CloseElement();

                        builder.CloseElement();

                        builder.OpenElement(innerSeq + 14, "div");
                        builder.AddAttribute(innerSeq + 15, "class", "drop-target");
                        builder.AddAttribute(innerSeq + 16, "ondrop",
                            EventCallback.Factory.Create<DragEventArgs>(this, (e) => handleDropInColumn(i, columnControl, e)));
                        builder.AddAttribute(innerSeq + 17, "ondragover",
                            EventCallback.Factory.Create<DragEventArgs>(this, e => { }));
                        builder.AddAttribute(innerSeq + 18, "ondragover:preventDefault", true);
                        builder.CloseElement();
                    }
                }

                builder.CloseElement();
            }

            builder.CloseElement();
        }
    }
}