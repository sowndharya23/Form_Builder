namespace FormBuilder.Model
{
    public class FormEntry
    {
        public Guid EntryId { get; set; } = Guid.NewGuid();
        public int FormId { get; set; }
        public Dictionary<string, string> Data { get; set; } = new Dictionary<string, string>();
    }
}
