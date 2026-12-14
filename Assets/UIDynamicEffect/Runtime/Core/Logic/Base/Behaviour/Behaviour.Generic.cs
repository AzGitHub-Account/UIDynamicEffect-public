using UnityEngine;

namespace UIDynamicEffect.Runtime
{
    /// <summary>
    /// 强类型行为基类
    /// TData 为该行为绑定的数据类型 (与Data侧的 [MessagePackBindLogic] 保持一致)
    /// 该类负责： 1.类型校验 2.把非泛型的OnParse/OnRecycle转成强类型回调
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public abstract class Behaviour<TData> : Behaviour where TData : DataBehaviour
    {
        /// <summary>强类型数据引用, Behaviour.Recycle() 触发 OnRecycle 后置为 null</summary>
        protected TData Data { get; private set; }

        protected sealed override bool _isValid => Data != null && _isValidTarget;

        public sealed override void Parse(Transform transform, DataBehaviour dataBehaviour)
        {
            if (!(dataBehaviour is TData typed))
            {
                Log.Err($"[Behaviour.TData] type mismatch, skip. logic={GetType().Name}, " +
                    $"expect={typeof(TData).Name}, actual={(dataBehaviour == null ? "null" : dataBehaviour.GetType().Name)}");
                return;
            }
            Data = typed;
            base.Parse(transform, typed);       // 基类完成Parse并回调OnParse
        }

        /// <summary>桥接: 把基类非泛型 OnParse 转发到强类型回调</summary>
        protected sealed override void OnParse(Transform transform, DataBehaviour dataBehaviour)
        {
            OnParseTyped(transform, Data);
        }

        /// <summary>子类在这里取组件、缓存引用; data 保证非空</summary>
        protected abstract void OnParseTyped(Transform transform, TData data);

        protected sealed override void OnRecycle()
        {
            OnRelease();
            Data = null;
        }

        protected virtual void OnRelease() { }
    }
}