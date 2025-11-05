namespace FormBuilder.Model
{
    public class FormVersionHistory
    {
        public int Id { get; set; }
        public int FormTemplateId { get; set; }
        public int Version { get; set; }
        public string VersionName { get; set; }
        public string FormDataSnapshot { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string Changes { get; set; }
    }
}
