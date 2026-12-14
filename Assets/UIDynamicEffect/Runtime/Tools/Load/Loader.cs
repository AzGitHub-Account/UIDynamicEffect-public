using System;
using System.Threading.Tasks;
using UnityEngine.Networking;


namespace UIDynamicEffect.Runtime
{
    public enum LoadError { None, Timeout, Network, NotFound, Unknown }

    public interface IAssetLoader
    {
        Task LoadBytesAsync(string url, Action<byte[], LoadError> completed, float timeoutSeconds);
    }

    public class Loader : IAssetLoader
    {
        public async Task LoadBytesAsync(string url, Action<byte[], LoadError> completed, float timeoutSeconds = 5f)
        {
            byte[] result = null;
            LoadError error = LoadError.None;
            UnityWebRequest request = null;
            try
            {
                request = UnityWebRequest.Get(url);

                var tcs = new TaskCompletionSource<bool>();
                var op = request.SendWebRequest();
                op.completed += _ => tcs.TrySetResult(true);

                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(timeoutSeconds));
                var winner = await Task.WhenAny(tcs.Task, timeoutTask);

                if (winner == timeoutTask)
                {
                    request.Abort();
                    Log.Err($"[Loader]: Timeout({timeoutSeconds}s): {url}");
                    error = LoadError.Timeout;
                }
                else if (request.result == UnityWebRequest.Result.Success)
                {
                    result = request.downloadHandler.data;
                }
                else
                {
                    Log.Err($"[Loader]: Failed: {url}, error={request.error}");
                    error = MapError(request);
                }
            }
            catch (Exception e)
            {
                Log.Err($"[Loader]: Exception: {url}\n{e}");
                error = LoadError.Unknown;
            }
            finally
            {
                request?.Dispose();
                try { completed?.Invoke(result, error); }
                catch (Exception cbEx) { Log.Err($"[Loader]: completed threw: {cbEx}"); }
            }
        }
        private static LoadError MapError(UnityWebRequest request)
        {
            if (request.responseCode == 404) return LoadError.NotFound;
            if (request.result == UnityWebRequest.Result.ConnectionError) return LoadError.Network;
            if (request.error != null && request.error.Contains("not found", StringComparison.OrdinalIgnoreCase))
                return LoadError.NotFound;
            return LoadError.Unknown;
        }
    }
}