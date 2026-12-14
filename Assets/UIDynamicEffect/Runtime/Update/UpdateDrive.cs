using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public class UpdateDrive : MonoBehaviour
    {
        private Delegates.UpdateHandler _onUpdateDelegateDeltaTime;
        void Awake()
        {
            _onUpdateDelegateDeltaTime += Manager.Instance.Update;
        }

        void Update()
        {
            _onUpdateDelegateDeltaTime?.Invoke(Time.deltaTime);
        }

        void OnDestroy()
        {
            _onUpdateDelegateDeltaTime -= Manager.Instance.Update;
            Manager.Instance.UnloadAll();
        }
    }
}