namespace FormBuilder.Base
{
    public class ColumnControl : FormControlBase, IFormControl
    {
        public int ColumnCount { get; set; }
        public List<List<IFormControl>> Columns { get; set; }
        public string LayoutType { get; set; } 
        public bool EqualWidthColumns { get; set; } = true; 
        public ColumnControl(int count, string layoutType = "2-Columns")
        {
            Type = "ColumnControl";
            ColumnCount = count;
            LayoutType = layoutType;
            Columns = Enumerable.Range(0, count)
                                .Select(_ => new List<IFormControl>())
                                .ToList();
        }
    }

}
