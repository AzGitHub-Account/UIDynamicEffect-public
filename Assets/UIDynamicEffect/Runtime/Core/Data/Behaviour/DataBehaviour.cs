using MessagePack;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Behaviour.Base, null)]
    [MessagePackBindLogic(typeof(Behaviour), null)]
#endif
    [System.Serializable]
    public abstract partial class DataBehaviour : IBehaviourData
    {
        [Min(0)][Key(0)] public float EnterTime = 0f;
        [Min(0)][Key(1)][Tooltip("时长为0时只执行Enter")] public float Duration = 0f;
        [Key(2)][Tooltip("其中,Passive为被动循环,对于Behaviour无效")] public LoopMode Loop = LoopMode.None;
        [Key(3)][Tooltip("缓动曲线名")] public string CurveName = string.Empty;

        [IgnoreMember]
        public float ExitTime => EnterTime + Duration;

        public void Recycle()
        {
            EnterTime = 0f;
            Duration = 0f;
            Loop = LoopMode.None;
            CurveName = string.Empty;
            OnRecycle();
        }

        protected virtual void OnRecycle() { }
    }
}