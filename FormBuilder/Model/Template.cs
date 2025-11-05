using FormBuilder.Base;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace FormBuilder.Model
{
    public  class Template
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category {  get; set; }   
        public string Description { get; set; }
        public string TemplateData { get; set; }
        public string IsDeleted { get; set; } = "A";
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
    }
}

