namespace FormBuilder.Base
{
    public interface IFormControl
    {
        
        int Id { get; set; }
        string Label { get; set; }
        string Type { get; }
    }
}
