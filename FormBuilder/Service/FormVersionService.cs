using FormBuilder.Base;
using FormBuilder.Model;
using Newtonsoft.Json;

namespace FormBuilder.Service
{
    public class FormVersionService
    {
        public async Task<FormTemplate> CreateNewVersion(FormTemplate currentForm,string verionName,string CreatedBy)
        {
            var newversion = new FormTemplate
            {
                Name = currentForm.Name,
                FormData = JsonConvert.SerializeObject(currentForm.Controls),
                Controls = currentForm.Controls.Select(c => CloneControl(c)).ToList(),
                 Version = currentForm.Version + 1,
                 CreatedBy = CreatedBy,
                 CreatedDate = DateTime.UtcNow,
            };

            currentForm.IsLatestVersion = false;
            return newversion;
        }
        public FormControlBase CloneControl(FormControlBase control)
        {
            var json = JsonConvert.SerializeObject(control);
            return JsonConvert.DeserializeObject<FormControlBase>(json);
        }
    }
}
