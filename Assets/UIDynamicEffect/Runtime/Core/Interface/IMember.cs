

namespace UIDynamicEffect.Runtime
{
    public interface IMember
    {
        void Parse(DataMember dataMember);
        /// <summary>
        /// 重置时间、状态
        /// </summary>
        void Reset();
        /// <summary>
        /// 逐级同步时间
        /// </summary>
        /// <param name="time">成员播放的时间</param>
        void NotifyTime(float time);

        void Play();
        void Replay();
        void Pause();
        void Resume();
        void Stop();
    }
}