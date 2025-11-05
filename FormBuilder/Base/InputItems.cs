namespace FormBuilder.Base
{
    public class InputItems
    {
        public InputItems(string name, List<InputControls> controls)
        {
            Name = name;
            Controls = controls;
        }

        public string Name { get; set; }
        public List<InputControls> Controls { get; set; }
    }
}
