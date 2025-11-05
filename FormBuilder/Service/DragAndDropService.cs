namespace FormBuilder.Service
{
        public class DragAndDropService
        {
            public string DraggedControlType { get; private set; }

            public void SetDraggedControlType(string controlType)
            {
                DraggedControlType = controlType;
            }

            public void ClearDraggedControlType()
            {
                DraggedControlType = null;
            }
        }
}
