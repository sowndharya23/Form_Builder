using FormBuilder;
using FormBuilder.Base;
using FormBuilder.Model;
using FormBuilder.Pages;
using FormBuilder.Renderers;
using FormBuilder.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace FormBuilder.Base
{
    public enum FieldSize { Small, Medium, Large }
    public enum InputTextCase { None, Lowercase, Uppercase, Capitalize }

    public class FormDesignerBase : ComponentBase
    {
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }
        [Inject]
        protected NavigationManager Navigation { get; set; }
        protected string _currentView = "Designer";
        public FormTemplate _formTemplate = new FormTemplate();
        public Template _Template = new Template();
        public FormControlBase? _selectedControl;
        public bool _isSaving = false;
        public string _statusMessage = string.Empty;
        public string _draggedControlType = string.Empty;
        public string _draggedControlLabel = string.Empty;
        public List<FormTemplate> Forms { get; set; } = new List<FormTemplate>();
        public List<FormEntry> _formEntries = new List<FormEntry>();
        public int? draggedIndex;
        public int? _hoveredDropIndex = null;
        public FormControlBase? _hoveredControl;
        public int? CreatedFormId { get; set; }
        [Parameter]
        public int Id { get; set; }
        
        public ColumnControl? _draggedFromColumn = null;
        public int? _draggedFromColumnIndex = null;
        public int? _draggedFromInnerIndex = null;
        public EditFieldModel? _editFieldsModal;
        public FormVersionService _formVersionService;
        public List<FormVersionHistory> VersionHistory = new List<FormVersionHistory>();
        protected bool _showVersionHistory = false;
        protected bool _showConditionalLogic = false;
        protected bool _showExportImport = false;
        [Parameter]
        public int FormId { get; set; }
        [Parameter]
        public int TemplateId { get; set; }
        protected List<FormControlBase> FormControls { get; set; } = new();
        public FormResponse formResponse = new();
        [Parameter]
        [SupplyParameterFromQuery]
        public string NewForm { get; set; }
        protected bool showCreateFormModal = false;
        protected string newFormName = "";
        protected string newFormDescription = "";
        public bool _isLoading = false;
        public bool _isTemplate = false;
        [Inject]
        public IAuthService AuthService { get; set; }
        protected override void OnInitialized()
        {
            if (!AuthService.IsAuthenticated)
            {
                Navigation.NavigateTo("");
            }
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();
            if (_isLoading) return;

            _isLoading = true;

            try
            {
                var uri = Navigation.ToAbsoluteUri(Navigation.Uri);
                var queryParams = System.Web.HttpUtility.ParseQueryString(uri.Query);
                var templateData = queryParams["template"];
                var fromTemplate = queryParams["fromTemplate"];
                var formName = queryParams["name"];
                var formDescription = queryParams["description"];
                var formCategory = queryParams["category"];
                _isTemplate = Navigation.Uri.Contains("/formtemplate", StringComparison.OrdinalIgnoreCase) ||
                    TemplateId > 0;
                FormControls = new List<FormControlBase>();
                _formTemplate.Controls = new List<FormControlBase>();

                if (Id != 0)  
                {
                    _isTemplate = false;
                    var formModel = await Helper.GetFormById(Id);
                    if (formModel != null && !string.IsNullOrWhiteSpace(formModel.FormData))
                    {
                        try
                        {
                            var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto };
                            FormControls = JsonConvert.DeserializeObject<List<FormControlBase>>(formModel.FormData, settings);
                            _formTemplate.Controls = FormControls;
                            _formTemplate.Name = formModel.Name;
                            _formTemplate.Description = formModel.Description;
                            _formTemplate.ShareToken = formModel.ShareToken;
                        }
                        catch (JsonException ex)
                        {
                            Console.WriteLine($"Error deserializing form data: {ex.Message}");
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(templateData) && fromTemplate == "true")
                {
                    _isTemplate = false;
                    try
                    {
                        var decodedTemplateData = Uri.UnescapeDataString(templateData);
                        var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto };
                        FormControls = JsonConvert.DeserializeObject<List<FormControlBase>>(decodedTemplateData, settings);
                        _formTemplate.Controls = FormControls;

                        if (!string.IsNullOrEmpty(formName))
                            _formTemplate.Name = Uri.UnescapeDataString(formName);
                        if (!string.IsNullOrEmpty(formDescription))
                            _formTemplate.Description = Uri.UnescapeDataString(formDescription);
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"Error deserializing template data from URL: {ex.Message}");
                    }
                }
                else if (TemplateId != 0)
                {
                    _isTemplate = true;
                    var templateModel = await Helper.GetTemplateJson(TemplateId);
                    if (templateModel != null && !string.IsNullOrWhiteSpace(templateModel.TemplateData))
                    {
                        try
                        {
                            var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto };
                            var controls = JsonConvert.DeserializeObject<List<FormControlBase>>(templateModel.TemplateData, settings);
                            _formTemplate.Name = templateModel.Name;
                            _formTemplate.Description = templateModel.Description;
                            FormControls = controls ?? new List<FormControlBase>();
                            _formTemplate.Controls = FormControls;
                        }
                        catch (JsonException ex)
                        {
                            Console.WriteLine($"Error deserializing template data: {ex.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Template not found or has no template data");
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(formName))
                        _formTemplate.Name = Uri.UnescapeDataString(formName);
                    if (!string.IsNullOrEmpty(formDescription))
                        _formTemplate.Description = Uri.UnescapeDataString(formDescription);
                    if(!string.IsNullOrEmpty(formCategory))
                        _Template.Category = Uri.UnescapeDataString(formCategory);
                    
                }

                StateHasChanged(); 
            }
            finally
            {
                _isLoading = false;
            }
        }
        protected void CloseCreateFormModal()
        {
            showCreateFormModal = false;
            newFormName = "";
            newFormDescription = "";
            StateHasChanged();
        }
        protected void ShowCreateFormModal()
        {
            newFormName = _formTemplate.Name + " - Copy";
            newFormDescription = _formTemplate.Description;
            showCreateFormModal = true;
            StateHasChanged();
        }
        public void ResetDragState()
        {
            draggedIndex = null;
            _draggedControlType = null;
            _draggedControlLabel = null;
            _hoveredDropIndex = null;
            _draggedFromColumn = null;
            _draggedFromColumnIndex = null;
            _draggedFromInnerIndex = null;
            StateHasChanged();
        }

        public void ChangeView(string viewName)
        {
            _currentView = viewName;
        }

        public void HandleDragStartFromPalette(string controlType, string controlLabel)
        {
            _draggedControlType = controlType;
            _draggedControlLabel = controlLabel;
            draggedIndex = null;
        }

        public void HandleDragLeave(DragEventArgs e)
        {
            _hoveredDropIndex = null;
            this.StateHasChanged();
        }

        public void HandleDragOver(DragEventArgs e, int target)
        {
            _hoveredDropIndex = target;
            if (draggedIndex.HasValue)
            {
                e.DataTransfer.DropEffect = "move";
            }
            else
            {
                e.DataTransfer.DropEffect = "copy";
            }
            this.StateHasChanged();
        }

        public void HandleCanvasDragOver(DragEventArgs e)
        {
            if (!_formTemplate.Controls.Any())
                HandleDragOver(e, 0);
        }

        public void HandleCanvasDrop(DragEventArgs e)
        {
            if (!_formTemplate.Controls.Any())
                HandleDrop(0, e);
        }

        public void NormalizeColumns(ColumnControl columnControl)
        {
            var nonEmptyColumns = columnControl.Columns.Count(c => c.Count > 0);

            if (nonEmptyColumns == 0)
            {
                _formTemplate.Controls.Remove(columnControl);
                return;
            }

            if (columnControl.ColumnCount == 3 && nonEmptyColumns <= 2)
            {
                var newWrapper = new ColumnControl(2, "2-Columns");
                int destCol = 0;
                for (int srcCol = 0; srcCol < 3 && destCol < 2; srcCol++)
                {
                    if (columnControl.Columns[srcCol].Count > 0)
                    {
                        newWrapper.Columns[destCol].AddRange(columnControl.Columns[srcCol]);
                        destCol++;
                    }
                }

                ReplaceWrapper(columnControl, newWrapper);
                return;
            }

            if (columnControl.ColumnCount == 2 && nonEmptyColumns == 1)
            {
                var singleControl = columnControl.Columns.First(c => c.Count > 0).FirstOrDefault();
                if (singleControl is FormControlBase singleBase)
                {
                    ReplaceWrapper(columnControl, singleBase);
                }
            }

            if (nonEmptyColumns == 1)
            {
                var singleControl = columnControl.Columns.First(c => c.Count > 0).FirstOrDefault();
                if (singleControl is FormControlBase singleBase)
                {
                    ReplaceWrapper(columnControl, singleBase);
                }
            }
        }

        public void ReplaceWrapper(ColumnControl oldWrapper, IFormControl replacement)
        {
            var idx = _formTemplate.Controls.IndexOf(oldWrapper);
            if (idx >= 0)
            {
                _formTemplate.Controls[idx] = replacement as FormControlBase;
            }
        }

        public void ReplaceWrapper(ColumnControl oldWrapper, ColumnControl newWrapper)
        {
            var idx = _formTemplate.Controls.IndexOf(oldWrapper);
            if (idx >= 0)
            {
                _formTemplate.Controls[idx] = newWrapper;
            }
        }

        public void HandleDeleteControl(IFormControl control, int columnIndex, ColumnControl columnControl)
        {
            if (columnControl == null || columnControl.Columns == null ||
                columnIndex < 0 || columnIndex >= columnControl.Columns.Count ||
                columnControl.Columns[columnIndex] == null)
            {
                return;
            }

            var controlToRemove = columnControl.Columns[columnIndex].FirstOrDefault(c => c == control);
            if (controlToRemove != null)
            {
                columnControl.Columns[columnIndex].Remove(controlToRemove);
                EnsureColumnStructure(columnControl);
                StateHasChanged();
            }
        }

        public void UpdateColumnCount(ColumnControl columnControl, int newCount)
        {
            if (newCount == columnControl.ColumnCount) return;

            var oldColumns = columnControl.Columns ?? new List<List<IFormControl>>();
            columnControl.Columns = new List<List<IFormControl>>();
            columnControl.ColumnCount = newCount;
            for (int i = 0; i < newCount; i++)
            {
                if (i < oldColumns.Count && oldColumns[i] != null)
                {
                    columnControl.Columns.Add(oldColumns[i]);
                }
                else
                {
                    columnControl.Columns.Add(new List<IFormControl>());
                }
            }

            StateHasChanged();
        }

        public void HandleDropOnSingle(FormControlBase targetControl, DragEventArgs e)
        {
            if (draggedIndex.HasValue)
            {
                var control = _formTemplate.Controls[draggedIndex.Value];
                _formTemplate.Controls.RemoveAt(draggedIndex.Value);

                var idx = _formTemplate.Controls.IndexOf(targetControl);
                _formTemplate.Controls.Insert(idx + 1, control);

                UpdateControlOrder(_formTemplate.Controls);
                ResetDragState();
                return;
            }

            if (!string.IsNullOrEmpty(_draggedControlType))
            {
                var newControl = CreateControlInstance(_draggedControlType, _draggedControlLabel);
                if (newControl == null) return;

                var idx = _formTemplate.Controls.IndexOf(targetControl);
                if (targetControl is not ColumnControl)
                {
                    var colWrapper = new ColumnControl(2, "2-Columns");
                    colWrapper.Columns[0].Add(targetControl);
                    colWrapper.Columns[1].Add(newControl);
                    _formTemplate.Controls[idx] = colWrapper;
                }
                else
                {
                    var colWrapper = (ColumnControl)targetControl;
                    bool added = false;

                    for (int i = 0; i < colWrapper.ColumnCount; i++)
                    {
                        if (colWrapper.Columns[i].Count == 0)
                        {
                            colWrapper.Columns[i].Add(newControl);
                            added = true;
                            break;
                        }
                    }

                    if (!added && colWrapper.ColumnCount == 2)
                    {
                        var newWrapper = new ColumnControl(3, "3-Columns");
                        newWrapper.Columns[0].AddRange(colWrapper.Columns[0]);
                        newWrapper.Columns[1].AddRange(colWrapper.Columns[1]);
                        newWrapper.Columns[2].Add(newControl);
                        _formTemplate.Controls[idx] = newWrapper;
                    }
                    else if (!added)
                    {
                        colWrapper.Columns[0].Add(newControl);
                    }
                }

                ResetDragState();
            }
        }

        public void OnDragStartInner(ColumnControl parent, int columnIndex, int innerIndex, IFormControl control, DragEventArgs e)
        {
            ResetDragState();

            _draggedFromColumn = parent;
            _draggedFromColumnIndex = columnIndex;
            _draggedFromInnerIndex = innerIndex;
            draggedIndex = null;
            _draggedControlType = null;
            try
            {
                if (e?.DataTransfer != null)
                {
                    e.DataTransfer.DropEffect = "move";
                    e.DataTransfer.EffectAllowed = "move";
                }
            }
            catch
            {
                // ignore if runtime doesn't allow/need these properties
            }

            StateHasChanged();
        }

        public void HandleDrop(int dropIndex, DragEventArgs e)
        {
            try
            {
                if (!draggedIndex.HasValue && string.IsNullOrEmpty(_draggedControlType))
                    return;

                int target = dropIndex;

                if (!string.IsNullOrEmpty(_draggedControlType))
                {
                    var newControl = CreateControlInstance(_draggedControlType, _draggedControlLabel);
                    _formTemplate.Controls.Insert(
                        Math.Min(target, _formTemplate.Controls.Count),
                        newControl
                    );
                }
                else if (draggedIndex.HasValue)
                {
                    if (draggedIndex.Value == target)
                        return;

                    var control = _formTemplate.Controls[draggedIndex.Value];
                    _formTemplate.Controls.RemoveAt(draggedIndex.Value);

                    if (draggedIndex.Value < target)
                        target--;

                    _formTemplate.Controls.Insert(
                        Math.Min(target, _formTemplate.Controls.Count),
                        control
                    );
                }

                UpdateControlOrder(_formTemplate.Controls);
                StateHasChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Drop error: " + ex);
                throw;
            }
            finally
            {
                ResetDragState();
            }
        }

        private void EnsureColumnStructure(ColumnControl columnControl)
        {
            if (columnControl == null) return;
            if (columnControl.Columns == null)
            {
                columnControl.Columns = new List<List<IFormControl>>();
            }
            while (columnControl.Columns.Count < columnControl.ColumnCount)
            {
                columnControl.Columns.Add(new List<IFormControl>());
            }
            while (columnControl.Columns.Count > columnControl.ColumnCount)
            {
                columnControl.Columns.RemoveAt(columnControl.Columns.Count - 1);
            }

            for (int i = 0; i < columnControl.Columns.Count; i++)
            {
                if (columnControl.Columns[i] == null)
                {
                    columnControl.Columns[i] = new List<IFormControl>();
                }
            }
        }

        public void HandleDropInColumn(int columnIndex, ColumnControl columnControl, DragEventArgs e)
        {
            EnsureColumnStructure(columnControl);

            if (columnControl == null || columnControl.Columns == null || columnIndex < 0 || columnIndex >= columnControl.Columns.Count)
            {
                ResetDragState();
                return;
            }

            if (columnControl.Columns[columnIndex] == null)
            {
                columnControl.Columns[columnIndex] = new List<IFormControl>();
            }

            if (!string.IsNullOrEmpty(_draggedControlType))
            {
                var newControl = CreateControlInstance(_draggedControlType, _draggedControlLabel);
                columnControl.Columns[columnIndex].Add(newControl);
                ResetDragState();
                return;
            }

            if (_draggedFromColumn != null && _draggedFromColumnIndex.HasValue && _draggedFromInnerIndex.HasValue)
            {
                if (_draggedFromColumn.Columns == null ||
                    _draggedFromColumnIndex.Value >= _draggedFromColumn.Columns.Count ||
                    _draggedFromColumn.Columns[_draggedFromColumnIndex.Value] == null ||
                    _draggedFromInnerIndex.Value >= _draggedFromColumn.Columns[_draggedFromColumnIndex.Value].Count)
                {
                    ResetDragState();
                    return;
                }

                var moved = _draggedFromColumn.Columns[_draggedFromColumnIndex.Value][_draggedFromInnerIndex.Value];
                _draggedFromColumn.Columns[_draggedFromColumnIndex.Value].RemoveAt(_draggedFromInnerIndex.Value);

                columnControl.Columns[columnIndex].Add(moved);
                EnsureColumnStructure(_draggedFromColumn);

                ResetDragState();
                return;
            }
        }

        public void HandleDropOnControl(ColumnControl parent, int columnIndex, IFormControl targetControl, DragEventArgs e)
        {
            if (!string.IsNullOrEmpty(_draggedControlType))
            {
                var newControl = CreateControlInstance(_draggedControlType, _draggedControlLabel);
                var list = parent.Columns[columnIndex];
                var idx = list.IndexOf(targetControl);
                if (idx >= 0) list.Insert(idx + 1, newControl);
                ResetDragState();
                return;
            }
            if (_draggedFromColumn != null && _draggedFromColumnIndex.HasValue && _draggedFromInnerIndex.HasValue)
            {
                var sourceList = _draggedFromColumn.Columns[_draggedFromColumnIndex.Value];
                var moved = sourceList[_draggedFromInnerIndex.Value];
                sourceList.RemoveAt(_draggedFromInnerIndex.Value);

                var destList = parent.Columns[columnIndex];
                var destIdx = destList.IndexOf(targetControl);
                destList.Insert(destIdx + 1, moved);

                NormalizeColumns(_draggedFromColumn);
                ResetDragState();
                return;
            }
            if (draggedIndex.HasValue)
            {
                var control = _formTemplate.Controls[draggedIndex.Value];
                _formTemplate.Controls.RemoveAt(draggedIndex.Value);

                var destList = parent.Columns[columnIndex];
                var idx = destList.IndexOf(targetControl);
                destList.Insert(idx + 1, control);

                UpdateControlOrder(_formTemplate.Controls);
                ResetDragState();
            }
        }

        public async Task ConfirmDelete(FormControlBase control)
        {
            _statusMessage = "Are you sure you want to delete this control?";
            bool confirmed = await JSRuntime.InvokeAsync<bool>("OpenAlertModal", "Deletealert", "deletealertmsg", _statusMessage);
            if (confirmed)
            {
                RemoveControl(control);
            }
        }

        public void UpdateControlOrder(List<FormControlBase> newOrder)
        {
            for (int i = 0; i < newOrder.Count; i++)
            {
                newOrder[i].Order = i + 1;
            }
            _formTemplate.Controls = newOrder;
        }

        public void SelectControl(IFormControl control)
        {
            _selectedControl = control as FormControlBase;
        }

        public void RemoveControl(IFormControl controlToRemove)
        {
            if (controlToRemove == null) return;

            if (controlToRemove is FormControlBase fcb && _formTemplate.Controls.Contains(fcb))
            {
                _formTemplate.Controls.Remove(fcb);
                if (_selectedControl == fcb) _selectedControl = null;
                return;
            }

            foreach (var top in _formTemplate.Controls)
            {
                if (top is ColumnControl col)
                {
                    for (int c = 0; c < col.Columns.Count; c++)
                    {
                        if (col.Columns[c].Contains(controlToRemove))
                        {
                            col.Columns[c].Remove(controlToRemove);
                            if (_selectedControl == controlToRemove) _selectedControl = null;
                            return;
                        }
                    }
                }
            }
        }

        public void OnDragStart(FormControlBase control, DragEventArgs e)
        {
            ResetDragState();
            draggedIndex = _formTemplate.Controls.IndexOf(control);
            e.DataTransfer.DropEffect = "move";
        }

        public void AddDropdownOption(DropdownControl control)
        {
            control.Options.Add($"Option {control.Options.Count + 1}");
        }

        public void DeleteDropdownOption(DropdownControl control, string option)
        {
            control.Options.Remove(option);
        }

        public void AddRadioOption(RadioControl control)
        {
            control.Options.Add($"Option {control.Options.Count + 1}");
        }

        public void DeleteRadioOption(RadioControl control, string option)
        {
            control.Options.Remove(option);
        }

        public async Task SaveToApi()
        {
            _isSaving = true;
            _statusMessage = "Saving...";

            try
            {
                bool success = false;
                if (_isTemplate || Navigation.Uri.Contains("/formtemplate", StringComparison.OrdinalIgnoreCase) || TemplateId > 0)
                {
                    await SaveTemplate();
                    return;
                }
                else
                {
                    if (Id > 0)
                    {
                        var result = await Helper.PutAsJsonAsync(Id, _formTemplate);
                        success = result != null;
                        _statusMessage = result ? "Form updated successfully!" : "Form update failed!";
                    }
                    else
                    {
                        var result = await Helper.PostFormAsync(_formTemplate);
                        success = result != null && result._statusMessage?.Contains("success", StringComparison.OrdinalIgnoreCase) == true;
                        _statusMessage = success ? "Form created successfully!" : "Form creation failed!";
                    }

                    if (success)
                    {
                        await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "savealertmsg", _statusMessage);

                        if (Id == 0 )
                        {
                            await Task.Delay(2000); 
                            Navigation.NavigateTo("dashboard"); 
                        }
                    }
                    else
                    {
                        await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "savealertmsg", _statusMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                _statusMessage = $"An unexpected error occurred: {ex.Message}";
                await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "savealertmsg", _statusMessage);
            }
            finally
            {
                _isSaving = false;
                StateHasChanged();
            }
        }

        protected async Task SaveTemplate()
        {

            try
            {
                bool success;

                if (_Template == null)
                {
                    _Template = new Template();
                }

                _Template.Name = _formTemplate.Name;
                _Template.Description = _formTemplate.Description;
                _Template.TemplateData = JsonConvert.SerializeObject(_formTemplate.Controls,
                    new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
               

                if (TemplateId > 0)
                { 
                    _Template.ModifiedDate = DateTime.Now;
                    success = await Helper.UpdateTemplateAsync(_Template);
                    _statusMessage = success ? "Template updated successfully!" : "Template update failed!";
                }
                else
                {
                    _Template.CreatedDate = DateTime.Now;
                    _Template.IsDeleted = "A";
                    success = await Helper.SaveTemplateAsync(_Template);
                    _statusMessage = success ? "Template created successfully!" : "Template creation failed!";
                }

                if (success)
                {
                    await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "savealertmsg", _statusMessage);
                    Navigation.NavigateTo("templates");
                    if (TemplateId == 0)
                    {
                        await Task.Delay(2000);
                        Navigation.NavigateTo("allforms");
                    }
                    else
                    {
                        await Task.Delay(2000);
                        Navigation.NavigateTo("templates");
                    }
                }
                else
                {
                    await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "savealertmsg", _statusMessage);
                }
            }
            catch (Exception ex)
            {
                _statusMessage = $"Error saving template: {ex.Message}";
                await JSRuntime.InvokeVoidAsync("OpenAlertModal", "savealert", "savealertmsg", _statusMessage);
            }
        }
        public FormControlBase? CreateControlInstance(string type, string label)
        {
            FormControlBase? newControl = type switch
            {
                "TextControl" => new TextControl { Label = label },
                "EmailControl" => new EmailControl { Label = label },
                "TextAreaControl" => new TextAreaControl { Label = label },
                "DateControl" => new DateControl { Label = label },
                "DropdownControl" => new DropdownControl { Label = label },
                "RadioControl" => new RadioControl { Label = label },
                "PhoneControl" => new PhoneControl { Label = label },
                "NameControl" => new NameControl { Label = label },
                "CheckboxControl" => new CheckboxControl { Label = label },
                "AddressControl" => new AddressControl { Label = label },
                "ColumnControl2" => new ColumnControl(2, "2-Columns") { Label = "2 Columns" },
                "ColumnControl3" => new ColumnControl(3, "3-Columns") { Label = "3 Columns" },
                _ => null
            };

            if (newControl != null)
            {
                if (string.IsNullOrWhiteSpace(newControl.Label) || newControl.Label == "Untitled Field")
                    newControl.Label = label;

                if (string.IsNullOrWhiteSpace(newControl.Type))
                    newControl.Type = type;
            }

            return newControl;
        }
        private Dictionary<string, string> tempData = new Dictionary<string, string>();

        public string GetValue(string key)
        {
            if (tempData.TryGetValue(key, out var val))
            {
                return val;
            }
            return string.Empty;
        }

        public void SetValue(string key, string value)
        {
            tempData[key] = value ?? string.Empty;
            formResponse.ResponseData = JsonConvert.SerializeObject(tempData);
            StateHasChanged();
        }


        public RenderFragment GetControlMarkup(IFormControl control) => builder =>
        {
            RenderingBase rendering = new RenderingBase();
            if (control is not FormControlBase baseControl)
            {
                return;
            }

            string fieldSizeClass = rendering.GetFieldSizeClass(baseControl.FieldSize);
            string inputTextCaseClass = rendering.GetInputTextCaseClass(baseControl.InputTextCase);

            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", $"form-control-container {fieldSizeClass}");

            bool skipOuterLabel = control is NameControl
                    || control is AddressControl;

            if (!skipOuterLabel && !baseControl.HideFieldLabel)
            {
                builder.OpenElement(2, "label");
                builder.AddAttribute(3, "for", baseControl.Id);
                builder.AddContent(4, baseControl.Label);
                builder.CloseElement();
            }

            builder.OpenElement(5, "div");
            builder.AddAttribute(6, "class", "control-content-wrapper");

            switch (baseControl)
            {
                case NameControl nameControl:
                    rendering.RenderNameControl(builder, nameControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case AddressControl addressControl:
                    rendering.RenderAddressControl(builder, addressControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case PhoneControl phoneControl:
                    rendering.RenderPhoneControl(builder, phoneControl, fieldSizeClass, GetValue,SetValue);
                    break;
                
                case EmailControl emailControl:
                    rendering.RenderEmailControl(builder,emailControl,fieldSizeClass, GetValue,SetValue);
                    break;
                case TextControl:
                case DateControl:
                    rendering.RenderInputControl(builder, baseControl, inputTextCaseClass, fieldSizeClass, GetValue, SetValue);
                    break;
                case TextAreaControl:
                    rendering.RenderTextAreaControl(builder, baseControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case DropdownControl dropdownControl:
                    rendering.RenderDropdownControl(builder, dropdownControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case RadioControl radioControl:
                    rendering.RenderRadioControl(builder, radioControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case CheckboxControl checkboxControl:
                    rendering.RenderCheckboxControl(builder, checkboxControl, fieldSizeClass, GetValue, SetValue);
                    break;

                case ColumnControl columnControl:
                    rendering.RenderColumnControl(
                        builder,
                        columnControl,
                        HandleDropInColumn,
                        GetControlMarkup,
                        HandleDeleteControl,
                        OnDragStartInner
                    );
                    break;

                default:
                    builder.AddContent(145, $"Control type not supported: {baseControl.Type}");
                    break;
            }

            builder.CloseElement();
            builder.CloseElement();
        };

        public void CopyControlProperties(FormControlBase source, FormControlBase target)
        {
            target.PlaceholderText = source.PlaceholderText;
            target.FieldSize = source.FieldSize;
            target.HideFieldLabel = source.HideFieldLabel;

            if (source is NameControl sourceName && target is NameControl targetName)
            {
                targetName.ShowFirstName = sourceName.ShowFirstName;
                targetName.FirstNameMandatory = sourceName.FirstNameMandatory;
                targetName.ShowMiddleName = sourceName.ShowMiddleName;
                targetName.MiddleNameMandatory = sourceName.MiddleNameMandatory;
                targetName.ShowLastName = sourceName.ShowLastName;
                targetName.LastNameMandatory = sourceName.LastNameMandatory;
                targetName.ShowElementsLabel = sourceName.ShowElementsLabel;
            }

            else if (source is DropdownControl sourceDropdown && target is DropdownControl targetDropdown)
            {
                targetDropdown.Options = new List<string>(sourceDropdown.Options);
            }
            else if (source is RadioControl sourceRadio && target is RadioControl targetRadio)
            {
                targetRadio.Options = new List<string>(sourceRadio.Options);
            }
            else if (source is TextControl sourceText && target is TextControl targetText)
            {
                targetText.DefaultValue = sourceText.DefaultValue;
                targetText.MaxLength = sourceText.MaxLength;
                targetText.InputTextCase = sourceText.InputTextCase;
            }
        }

        public RenderFragment RenderProperties(FormControlBase control) => builder =>
        {
            var seq = 0;

            // Basic Info
            builder.OpenElement(seq++, "div");
            builder.AddMarkupContent(seq++, "<h6>Basic Info</h6>");
            builder.AddMarkupContent(seq++, "<label>Label</label>");
            builder.OpenElement(seq++, "input");
            builder.AddAttribute(seq++, "class", "form-control");
            builder.AddAttribute(seq++, "value", control.Label);
            builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e => control.Label = e.Value?.ToString() ?? ""));
            builder.CloseElement();
            builder.CloseElement();


            // Specific controls
            if (control is TextControl text)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "control-properties");

                // Title
                builder.AddMarkupContent(seq++, "<h6>Textbox</h6>");

                // Placeholder Input
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "mb-3");

                builder.AddMarkupContent(seq++, "<label class='form-label'>Placeholder</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "text");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", text.PlaceholderText);
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    text.PlaceholderText = e.Value?.ToString() ?? "";
                }));
                builder.CloseElement(); // input
                builder.CloseElement(); // div.mb-3

                // Width Input
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "mb-3");

                builder.AddMarkupContent(seq++, "<label class='form-label'>Width (px)</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "number");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", control.WidthPx);
                builder.AddAttribute(seq++, "min", "50");
                builder.AddAttribute(seq++, "max", "1000");
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    if (int.TryParse(e.Value?.ToString(), out var val))
                        control.WidthPx = val;
                }));
                builder.CloseElement(); // input
                builder.CloseElement(); // div.mb-3

                builder.CloseElement(); // div.control-properties
            }
            else if (control is RadioControl radio)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "control-properties");

                builder.AddMarkupContent(seq++, "<h6>Radio Button Options</h6>");

                // Display existing options
                foreach (var option in radio.Options.ToList())
                {
                    builder.OpenElement(seq++, "div");
                    builder.AddAttribute(seq++, "class", "d-flex align-items-center mb-2");

                    // Option input
                    builder.OpenElement(seq++, "input");
                    builder.AddAttribute(seq++, "type", "text");
                    builder.AddAttribute(seq++, "class", "form-control me-2");
                    builder.AddAttribute(seq++, "value", option);
                    builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                    {
                        var idx = radio.Options.IndexOf(option);
                        if (idx >= 0) radio.Options[idx] = e.Value?.ToString() ?? "";
                    }));
                    builder.CloseElement();

                    // Delete button
                    builder.OpenElement(seq++, "button");
                    builder.AddAttribute(seq++, "type", "button");
                    builder.AddAttribute(seq++, "class", "btn btn-sm btn-danger");
                    builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, () => radio.Options.Remove(option)));
                    builder.AddContent(seq++, "Delete");
                    builder.CloseElement();

                    builder.CloseElement(); // div
                }

                // Add new option button
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "btn btn-sm btn-success mt-2");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, () => radio.Options.Add("New Option")));
                builder.AddContent(seq++, "+ Add Option");
                builder.CloseElement();

                // Default Value (for preselected option)
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "mb-3 mt-3");
                builder.AddMarkupContent(seq++, "<label class='form-label'>Default Selected Option</label>");
                builder.OpenElement(seq++, "select");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    radio.DefaultValue = e.Value?.ToString() ?? "";
                }));

                // Empty option
                builder.OpenElement(seq++, "option");
                builder.AddAttribute(seq++, "value", "");
                builder.AddContent(seq++, "-- None --");
                builder.CloseElement();

                // Options from the list
                foreach (var option in radio.Options)
                {
                    builder.OpenElement(seq++, "option");
                    builder.AddAttribute(seq++, "value", option);
                    builder.AddAttribute(seq++, "selected", option == radio.DefaultValue);
                    builder.AddContent(seq++, option);
                    builder.CloseElement();
                }
                builder.CloseElement(); // select
                builder.CloseElement(); // div.mb-3

                // Width
                builder.AddMarkupContent(seq++, "<label class='form-label'>Width (px)</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "number");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", control.WidthPx);
                builder.AddAttribute(seq++, "min", "50");
                builder.AddAttribute(seq++, "max", "1000");
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    if (int.TryParse(e.Value?.ToString(), out var val))
                        control.WidthPx = val;
                }));
                builder.CloseElement();

                builder.CloseElement(); // div.control-properties
            }
            else if (control is DropdownControl dd)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "control-properties");

                builder.AddMarkupContent(seq++, "<h6>Dropdown Options</h6>");

                // Options list
                foreach (var option in dd.Options.ToList())
                {
                    builder.OpenElement(seq++, "div");
                    builder.AddAttribute(seq++, "class", "d-flex align-items-center mb-2");

                    // Option input
                    builder.OpenElement(seq++, "input");
                    builder.AddAttribute(seq++, "type", "text");
                    builder.AddAttribute(seq++, "class", "form-control me-2");
                    builder.AddAttribute(seq++, "value", option);
                    builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                    {
                        var idx = dd.Options.IndexOf(option);
                        if (idx >= 0) dd.Options[idx] = e.Value?.ToString() ?? "";
                    }));
                    builder.CloseElement(); // input

                    // Delete button
                    builder.OpenElement(seq++, "button");
                    builder.AddAttribute(seq++, "type", "button");
                    builder.AddAttribute(seq++, "class", "btn btn-sm btn-danger");
                    builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, () => dd.Options.Remove(option)));
                    builder.AddContent(seq++, "Delete");
                    builder.CloseElement(); // button

                    builder.CloseElement(); // div.d-flex
                }

                // Add Option button
                builder.OpenElement(seq++, "div");
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "btn btn-sm btn-success mb-3");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, () => dd.Options.Add("New Option")));
                builder.AddContent(seq++, "Add Option");
                builder.CloseElement(); // button
                builder.CloseElement();

                // Width Input (outside the loop)
                builder.AddMarkupContent(seq++, "<label class='form-label'>Width (px)</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "number");
                builder.AddAttribute(seq++, "class", "form-control ");
                builder.AddAttribute(seq++, "value", control.WidthPx);
                builder.AddAttribute(seq++, "min", "50");
                builder.AddAttribute(seq++, "max", "1000");
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    if (int.TryParse(e.Value?.ToString(), out var val))
                        control.WidthPx = val;
                }));
                builder.CloseElement(); // input

                builder.CloseElement(); // div.control-properties
            }
            else if (control is ColumnControl col)
            {
                builder.AddMarkupContent(seq++, "<h6>Layout</h6>");
                builder.OpenElement(seq++, "select");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", col.ColumnCount.ToString());
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    if (int.TryParse(e.Value?.ToString(), out var val)) col.ColumnCount = val;
                }));
                for (int i = 1; i <= 4; i++)
                {
                    builder.OpenElement(seq++, "option");
                    builder.AddAttribute(seq++, "value", i.ToString());
                    builder.AddContent(seq++, $"{i} Column(s)");
                    builder.CloseElement();
                }
                builder.CloseElement();
            }
            else if (control is CheckboxControl cb)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "control-properties");

                builder.AddMarkupContent(seq++, "<h6>Checkbox Options</h6>");

                foreach (var option in cb.Options.ToList())
                {
                    builder.OpenElement(seq++, "div");
                    builder.AddAttribute(seq++, "class", "d-flex align-items-center mb-2");

                    // Checkbox for visibility toggle
                    builder.OpenElement(seq++, "input");
                    builder.AddAttribute(seq++, "type", "checkbox");
                    builder.AddAttribute(seq++, "checked", option.IsVisible);
                    builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                    {
                        option.IsVisible = (bool)(e.Value ?? false);
                    }));
                    builder.CloseElement();

                    // Input for option text
                    builder.OpenElement(seq++, "input");
                    builder.AddAttribute(seq++, "type", "text"); // Added missing type
                    builder.AddAttribute(seq++, "class", "form-control me-2 ms-2");
                    builder.AddAttribute(seq++, "value", option.Value);
                    builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                    {
                        option.Value = e.Value?.ToString() ?? "";
                    }));
                    builder.CloseElement();

                    // Delete button
                    builder.OpenElement(seq++, "button");
                    builder.AddAttribute(seq++, "type", "button"); // Added type
                    builder.AddAttribute(seq++, "class", "btn btn-sm btn-danger");
                    builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, () => cb.Options.Remove(option)));
                    builder.AddContent(seq++, "Delete");
                    builder.CloseElement();

                    builder.CloseElement(); // div
                }

                // Add new option button
                builder.OpenElement(seq++, "div");
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button"); // Added type
                builder.AddAttribute(seq++, "class", "btn btn-sm btn-primary mt-2");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, () => cb.Options.Add(new CheckboxOption())));
                builder.AddContent(seq++, "+ Add Option");
                builder.CloseElement();
                builder.CloseElement();

                builder.AddMarkupContent(seq++, "<label class='form-label mt-3'>Width (px)</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "number");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", control.WidthPx);
                builder.AddAttribute(seq++, "min", "50");
                builder.AddAttribute(seq++, "max", "1000");
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    if (int.TryParse(e.Value?.ToString(), out var val))
                        control.WidthPx = val;
                }));
                builder.CloseElement();

                builder.CloseElement(); // div.control-properties
            }



            else if (control is EmailControl emailControl)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "control-properties");

                builder.AddMarkupContent(seq++, "<h6>Email</h6>");


                // Placeholder
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "mb-3");
                builder.AddMarkupContent(seq++, "<label class='form-label'>Placeholder</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "text");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", emailControl.EmailPlaceholder);
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, evt =>
                    emailControl.EmailPlaceholder = evt.Value?.ToString() ?? ""));
                builder.CloseElement();
                builder.CloseElement(); // div.mb-3

                // Width
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "mb-3");
                builder.AddMarkupContent(seq++, "<label class='form-label'>Width (px)</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "number");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", control.WidthPx);
                builder.AddAttribute(seq++, "min", "50");
                builder.AddAttribute(seq++, "max", "1000");
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    if (int.TryParse(e.Value?.ToString(), out var val))
                        control.WidthPx = val;
                }));
                builder.CloseElement();
                builder.CloseElement(); // div.mb-3

                builder.CloseElement(); // div.control-properties
            }
            else if (control is PhoneControl phoneControl)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "control-properties");

                builder.AddMarkupContent(seq++, "<h6>Phone Control</h6>");

                

                // Placeholder
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "mb-3");
                builder.AddMarkupContent(seq++, "<label class='form-label'>Placeholder</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "text");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", phoneControl.PhonePlaceholdeholder);
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, evt =>
                    phoneControl.PhonePlaceholdeholder = evt.Value?.ToString() ?? ""));
                builder.CloseElement();
                builder.CloseElement(); // div.mb-3

                // Width
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "mb-3");
                builder.AddMarkupContent(seq++, "<label class='form-label'>Width (px)</label>");
                builder.OpenElement(seq++, "input");
                builder.AddAttribute(seq++, "type", "number");
                builder.AddAttribute(seq++, "class", "form-control");
                builder.AddAttribute(seq++, "value", control.WidthPx);
                builder.AddAttribute(seq++, "min", "50");
                builder.AddAttribute(seq++, "max", "1000");
                builder.AddAttribute(seq++, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e =>
                {
                    if (int.TryParse(e.Value?.ToString(), out var val))
                        control.WidthPx = val;
                }));
                builder.CloseElement();
                builder.CloseElement(); // div.mb-3

                builder.CloseElement(); // div.control-properties
            }


            else if(control is AddressControl a)
            {
                builder.OpenElement(seq++,"div");
                builder.AddMarkupContent(seq++, "<h6>Address Control</h6>");
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "class", "btn btn-primary mt-2");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, async () => await EditControlFieldsAsync(control)));
                builder.AddContent(seq++, "Edit Fields in Modal");
                builder.CloseElement();
                builder.CloseElement();
            }

            else if (control is NameControl n)
            {
                builder.OpenElement(seq++, "div");
                builder.AddMarkupContent(seq++, "<h6>Name Control</h6>");
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "class", "btn btn-primary mt-2");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, async () => await EditControlFieldsAsync(control)));
                builder.AddContent(seq++, "Edit Fields in Modal");
                builder.CloseElement();
                builder.CloseElement();
            }
            // Delete button
          
            builder.OpenElement(seq++, "button");
            builder.AddAttribute(seq++, "class", "btn btn-danger mt-3 ");
            builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create(this, () => ConfirmDelete(control)));
            builder.AddContent(seq++, "Delete Control");
            builder.CloseElement();
        };


        public async Task EditControlFieldsAsync(FormControlBase control)
        {
            var fields = new List<EditFieldModel.FieldInfo>();

            // Generic mapping based on control type
            switch (control)
            {

                //case TextControl t:
                //    fields.Add(new() { FieldName = "Label", Label = t.Label, Placeholder = t.DefaultValue, IsVisible = !t.HideFieldLabel, WidthPx = t.WidthPx });
                //    break;

                //case DropdownControl dd:
                //    fields.Add(new() { FieldName = "Label", Label = dd.Label, Placeholder = "", IsVisible = !dd.HideFieldLabel, WidthPx = dd.WidthPx });
                //    break;

                //case DateControl d:
                //    fields.Add(new() { FieldName = "Label", Label = d.Label, Placeholder = "", IsVisible = !d.HideFieldLabel, WidthPx = d.WidthPx });
                //    break;

                case AddressControl a:
                    fields.Add(new() { FieldName = "Street Address", Label = a.StreetAddressLabel, Placeholder = a.StreetAddressPlaceholder, IsVisible = a.ShowStreetAddress, WidthPx = a.StreetAddressWidthPx });
                    fields.Add(new() { FieldName = "Address Line 2", Label = a.AddressLine2Label, Placeholder = a.AddressLine2Placeholder, IsVisible = a.ShowAddressLine2, WidthPx = a.AddressLine2WidthPx });
                    fields.Add(new() { FieldName = "City", Label = a.CityLabel, Placeholder = a.CityPlaceholder, IsVisible = a.ShowCity, WidthPx = a.CityWidthPx });
                    fields.Add(new() { FieldName = "State", Label = a.StateLabel, Placeholder = a.StatePlaceholder, IsVisible = a.ShowState, WidthPx = a.StateWidthPx });
                    fields.Add(new() { FieldName = "Postal Code", Label = a.PostalCodeLabel, Placeholder = a.PostalCodePlaceholder, IsVisible = a.ShowPostalCode, WidthPx = a.PostalCodeWidthPx });
                    fields.Add(new() { FieldName = "Country", Label = a.CountryLabel, Placeholder = a.CountryPlaceholder, IsVisible = a.ShowCountry, WidthPx = a.CountryWidthPx });
                    break;

                case NameControl n:
                    fields.Add(new() { FieldName = "FirstName", Label = n.FirstNameLabel, Placeholder = n.FirstNamePlaceholder, IsVisible = n.ShowFirstName, WidthPx = n.FirstNameWidthPx });
                    fields.Add(new() { FieldName = "MiddleName", Label = n.MiddleNameLabel, Placeholder = n.MiddleNamePlaceholder, IsVisible = n.ShowMiddleName, WidthPx = n.MiddleNameWidthPx });
                    fields.Add(new() { FieldName = "LastName", Label = n.LastNameLabel, Placeholder = n.LastNamePlaceholder, IsVisible = n.ShowLastName, WidthPx = n.LastNameWidthPx });
                    break;

                //case PhoneControl p:
                //    fields.Add(new() { FieldName = "Label", Label = p.Label, Placeholder = p.PhonePlaceholdeholder, IsVisible = true, WidthPx = p.WidthPx });
                //    break;



                //case CheckboxControl c:
                //    fields.Add(new() { FieldName = "Label", Label = c.Label, Placeholder = "", IsVisible = c.IsVisible });
                //    foreach (var opt in c.Options)
                //    {
                //        fields.Add(new() { FieldName = "Option", Label = opt.Value, Placeholder = "", IsVisible = opt.IsVisible });
                //    }
                //    break;

               

            }

            var result = await _editFieldsModal.ShowModalAsync(fields);

            // Apply changes back to the control
            foreach (var f in result)
            {
                switch (control)
                {
                    //case TextControl t when f.FieldName == "Label":
                    //    t.Label = f.Label;
                    //    t.DefaultValue = f.Placeholder;
                    //    t.HideFieldLabel = !f.IsVisible;
                    //    break;

                    //case DropdownControl dd when f.FieldName == "Label":
                    //    dd.Label = f.Label;
                    //    dd.HideFieldLabel = !f.IsVisible;
                    //    break;

                    //case DateControl d when f.FieldName == "Label":
                    //    d.Label = f.Label;
                    //    d.HideFieldLabel = !f.IsVisible;
                    //    break;

                    case AddressControl a:
                        if (f.FieldName == "Street Address") { a.StreetAddressLabel = f.Label; a.StreetAddressPlaceholder = f.Placeholder; a.ShowStreetAddress = f.IsVisible; a.StreetAddressWidthPx = f.WidthPx; }
                        if (f.FieldName == "Address Line 2") { a.AddressLine2Label = f.Label; a.AddressLine2Placeholder = f.Placeholder; a.ShowAddressLine2 = f.IsVisible; a.AddressLine2WidthPx = f.WidthPx; }
                        if (f.FieldName == "City") { a.CityLabel = f.Label; a.CityPlaceholder = f.Placeholder; a.ShowCity = f.IsVisible; a.CityWidthPx = f.WidthPx; }
                        if (f.FieldName == "State") { a.StateLabel = f.Label; a.StatePlaceholder = f.Placeholder; a.ShowState = f.IsVisible; a.StateWidthPx = f.WidthPx; }
                        if (f.FieldName == "Postal Code") { a.PostalCodeLabel = f.Label; a.PostalCodePlaceholder = f.Placeholder; a.ShowPostalCode = f.IsVisible; a.PostalCodeWidthPx = f.WidthPx; }
                        if (f.FieldName == "Country") { a.CountryLabel = f.Label; a.CountryPlaceholder = f.Placeholder; a.ShowCountry = f.IsVisible; a.CountryWidthPx = f.WidthPx; }
                        break;

                    case NameControl n:
                        if (f.FieldName == "FirstName") { n.FirstNameLabel = f.Label; n.FirstNamePlaceholder = f.Placeholder; n.ShowFirstName = f.IsVisible; n.FirstNameWidthPx = f.WidthPx; }
                        if (f.FieldName == "MiddleName") { n.MiddleNameLabel = f.Label; n.MiddleNamePlaceholder = f.Placeholder; n.ShowMiddleName = f.IsVisible; n.MiddleNameWidthPx = f.WidthPx; }
                        if (f.FieldName == "LastName") { n.LastNameLabel = f.Label; n.LastNamePlaceholder = f.Placeholder; n.ShowLastName = f.IsVisible; n.LastNameWidthPx = f.WidthPx; }
                        break;

                    //case PhoneControl p:
                    //    if (f.FieldName == "Label")
                    //    {
                    //        p.Label = f.Label;
                    //        p.PhonePlaceholdeholder = f.Placeholder;
                    //    }
                    //    else if (f.FieldName == "WidthPx")
                    //    {
                    //        if (int.TryParse(f.Placeholder, out var width))
                    //            p.WidthPx = width;
                    //    }
                    //    break;

                    //case CheckboxControl c:
                    //    if (f.FieldName == "Label")
                    //    {
                    //        c.Label = f.Label;
                    //        c.IsVisible = f.IsVisible;
                    //    }
                    //    else if (f.FieldName == "Option")
                    //    {
                    //        for (int i = 0; i < c.Options.Count && i < result.Count; i++)
                    //        {
                    //            c.Options[i].Value = result[i].Label;
                    //            c.Options[i].IsVisible = result[i].IsVisible;
                    //        }
                    //    }
                    //    break;
                }
            }

            StateHasChanged();
        }
        public void ToggleVersionHistory()
        {
            _showVersionHistory= !_showVersionHistory;
            if (_showVersionHistory)
            {
                //LoadVersionHistory();
            }
        }
        public async Task SaveNewversion()
        {
            var versionName = await JSRuntime.InvokeAsync<string>("prompt", "Enter version name:", $"Version {_formTemplate.Version + 1}");
            if (!string.IsNullOrEmpty(versionName))
            {
                var newVersion = new FormTemplate
                {
                    Name = _formTemplate.Name,
                    FormData = JsonConvert.SerializeObject(_formTemplate.Controls),
                    Controls = CloneControls(_formTemplate.Controls),
                    Version = _formTemplate.Version + 1,
                    BaseVersionId = _formTemplate.Id,
                    CreatedDate = DateTime.UtcNow
                };

                // Save to API
                var result = await Helper.PostFormAsync(newVersion);
                if (result != null)
                {
                    _statusMessage = $"Version {newVersion.Version} saved successfully!";
                    await JSRuntime.InvokeVoidAsync("alert", _statusMessage);
                }
            }
        }
        private List<FormControlBase> CloneControls(List<FormControlBase> controls)
        {
            var cloned = new List<FormControlBase>();
            foreach (var control in controls)
            {
                var json = JsonConvert.SerializeObject(control);
                var clonedControl = JsonConvert.DeserializeObject<FormControlBase>(json);
                cloned.Add(clonedControl);
            }
            return cloned;
        }
    }
}
