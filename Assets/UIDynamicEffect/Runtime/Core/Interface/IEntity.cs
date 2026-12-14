

namespace UIDynamicEffect.Runtime
{
    public interface IEntity
    {
        void Parse(DataEntity dataEntity, string name);

        void Play(string memberName);
        void Pause(string memberName);
        void PauseAll();
        void Resume(string memberName);
        void ResumeAll();
        void Stop(string memberName);
        void StopAll();
    }
}