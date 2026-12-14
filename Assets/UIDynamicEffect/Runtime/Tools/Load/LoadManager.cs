using System;
using System.Threading.Tasks;


namespace UIDynamicEffect.Runtime
{
    public class LoadManager : SingletonBase<LoadManager>
    {
        private static Loader _loader;
        protected override void InitFinish()
        {
            base.InitFinish();
            _loader = new Loader();
        }

        public void LoadBytes(string relativePath, Action<byte[], LoadError> action)
        {
            string url = LoadPath.GetUrl(relativePath);
            _ = LoadBytesInternalAsync(url, action);
        }

        private async Task LoadBytesInternalAsync(string url, Action<byte[], LoadError> action)
        {
            try
            {
                await _loader.LoadBytesAsync(url, action);
            }
            catch (Exception e)
            {
                Log.Err($"[LoadManager]: unexpected: {url}\n{e}");
                action?.Invoke(null, LoadError.Unknown);
            }
        }
    }
}