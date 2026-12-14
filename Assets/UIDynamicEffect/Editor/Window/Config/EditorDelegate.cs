using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public static class EditorDelegate
    {
        public delegate void OnDataBehaviourChanged(DataBehaviour d);
        public delegate void OnDataComponentChanged();

        public delegate void OnScrollViewItemMenuOperation(int Index);
        public delegate void OnScrollViewItemMenuOperation_int_string(int Index, string str);

        public delegate void OnEditorWindowZoomChange(float value);
        public delegate void OnBehaviourRemoved(DataBehaviour normal);
        public delegate void OnComponentInfoHeightChange(float offset);
    }
}