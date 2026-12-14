using UnityEngine;


namespace UIDynamicEffect.Editor
{
    public class Zoom
    {
        private static Vector2 mDelta = Vector2.zero;
        private float ZoomScale = 1f;
        private float mMin = 0.1f;
        private float mMax = 10f;
        private ZoomCheckType mZoomCheckType = ZoomCheckType.None;
        public void Init(ZoomCheckType zoomCheckType = ZoomCheckType.ScrollWheel, float min = 0.1f, float max = 10f)
        {
            mZoomCheckType = zoomCheckType;
            ZoomScale = 1f;
            mMin = min;
            mMax = max;
        }

        public void Clear()
        {
            mDelta = Vector2.zero;
            ZoomScale = 1f;
            mMin = 0.1f;
            mMax = 10f;
            mZoomCheckType = ZoomCheckType.None;
        }

        public float Horizontal(Event e, in Rect rect)
        {
            Offset(e, in rect);
            ZoomScale = Mathf.Clamp(ZoomScale += mDelta.x, mMin, mMax);
            Use();
            return ZoomScale;
        }

        public float Vertical(Event e, in Rect rect)
        {
            Offset(e, in rect);
            ZoomScale = Mathf.Clamp(ZoomScale += mDelta.y, mMin, mMax);
            Use();
            return ZoomScale;
        }

        private void Use()
        {
            mDelta = Vector2.zero;
        }

        private const float _zoom_offset = 0.25f;
        private void Offset(Event e, in Rect rect)
        {
            switch (mZoomCheckType)
            {
                case ZoomCheckType.ScrollWheel:
                    if (e.isScrollWheel &&
                        (e.control || e.command) &&
                        rect.Contains(e.mousePosition))
                    {
                        var delta = e.delta;
                        // mDelta.x = delta.x / UNIT_PIXEL;
                        // mDelta.y = delta.y / UNIT_PIXEL;
                        mDelta = new Vector2(_zoom_offset * delta.normalized.y, _zoom_offset * delta.normalized.y);
                    }
                    break;
                case ZoomCheckType.TouchMove:
                    break;
                case ZoomCheckType.KeyCode:
                    if (e.control || e.command)
                    {
                        if (!rect.Contains(e.mousePosition) || e.type != EventType.KeyDown)
                        {
                            break;
                        }
                        KeyCode keyCode = e.keyCode;
                        if (keyCode == KeyCode.Minus || keyCode == KeyCode.KeypadMinus)
                        {
                            mDelta = new Vector2(-_zoom_offset, -_zoom_offset);
                        }
                        else if (keyCode == KeyCode.Plus || keyCode == KeyCode.KeypadPlus || keyCode == KeyCode.Equals)
                        {
                            mDelta = new Vector2(_zoom_offset, _zoom_offset);
                        }
                        else if (keyCode == KeyCode.Alpha0 || keyCode == KeyCode.Keypad0)
                        {
                            float v = 1f - ZoomScale;
                            mDelta = new Vector2(v, v);
                        }
                    }
                    break;
                default:
                    break;
            }
        }
    }

    public enum ZoomCheckType
    {
        None = 0,
        /// <summary>
        /// 按住'Ctrl/Command' + 鼠标中键滚动
        /// </summary>
        ScrollWheel = 1,
        /// <summary>
        /// 触控板两指缩放
        /// </summary>
        TouchMove = 2,
        /// <summary>
        /// 按住'ctrl/Command' + (+/-/0)
        /// </summary>
        KeyCode = 3,
    }
}