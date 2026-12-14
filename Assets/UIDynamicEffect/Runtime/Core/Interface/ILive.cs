


namespace UIDynamicEffect.Runtime
{
    public enum LiveState { None, Enter, Update, ReEnter, Exit, }

    public interface ILive
    {
        void Enter();
        void Update(float time);
        void Exit();
    }

    public class LiveBase : ILive, IPoolElement
    {
        public virtual void Enter() { OnEnter(); }
        public virtual void Update(float time) { OnUpdate(time); }
        public virtual void Exit() { OnExit(); }
        public virtual void Recycle() { OnRecycle(); }

        protected virtual void OnEnter() { }
        protected virtual void OnUpdate(float t) { }
        protected virtual void OnExit() { }
        protected virtual void OnRecycle() { }

        /// <summary>
        /// 运行状态快检
        /// </summary>
        /// <param name="lastTime">上一帧时间点</param>
        /// <param name="currTime">当帧时间点</param>
        /// <returns>是否活跃</returns>
        protected virtual bool IsActiveAtTime(float lastTime, float currTime) { return false; }
    }
}