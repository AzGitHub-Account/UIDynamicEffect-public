using System.Collections.Generic;
using UnityEngine;

namespace UIDynamicEffect.Runtime
{
    public sealed class Manager : SingletonBase<Manager>
    {
        private readonly ILogicFactory _logicFactory = new UnionFactoryAdapter();
        private readonly ITransformResolver _transformResolver = new FindToolTransformResolver();
        private readonly Dictionary<int, Player> _players = new Dictionary<int, Player>();
        private readonly List<int> _invalidPlayers = new List<int>();
        private readonly List<Player> _playerSnapshot = new List<Player>(64);
        private bool _isSnapshotDirty = true;
        private bool _isInitFinish = false;
        private float _cacheLastCheckTime;
        private float _playerLastCheckTime;

        #region public
        public void Update(float deltaTime)
        {
            UpdateFirst(deltaTime);
            UpdateSecond(deltaTime);
        }

        public int LoadAsync(GameObject gameObject)
        {
            if (gameObject == null) return Const.INVALID_RUNTIME_ID;
            return LoadAsync(gameObject.transform);
        }

        public int LoadAsync(Transform transform)
        {
            if (transform == null) return Const.INVALID_RUNTIME_ID;
            Player player = GetPlayer(transform);
            if (player == null)
            {
                player = new Player(transform, _logicFactory, _transformResolver);
                _players.Add(player.Id, player);
                _isSnapshotDirty = true;
            }
            player.LoadAsync();
            return player.Id;
        }

        public void ResetTime(int ID, string sMemberName)
        {
            Player player = GetPlayer(ID);
            if (player != null) player.ResetTime(sMemberName);
        }

        public void Play(int ID, string sMemberName)
        {
            Player player = GetPlayer(ID);
            if (player != null) player.Play(sMemberName);
            else Log.Normal("Player does not exist!");
        }

        public void Pause(int ID, string sMemberName)
        {
            Player player = GetPlayer(ID);
            if (player != null) player.Pause(sMemberName);
        }

        public void PauseAll()
        {
            foreach (var kv in _players)
                kv.Value.PauseAll();
        }

        public void Resume(int ID, string sMemberName)
        {
            Player player = GetPlayer(ID);
            if (player != null) player.Resume(sMemberName);
        }

        public void ResumeAll()
        {
            foreach (var kv in _players)
                kv.Value.ResumeAll();
        }

        public void Stop(int ID)
        {
            Player player = GetPlayer(ID);
            if (player != null) player.StopAll();
        }

        public void Stop(int ID, string sMemberName)
        {
            Player player = GetPlayer(ID);
            if (player != null) player.Stop(sMemberName);
        }

        public void Unload(int ID)
        {
            Player player = GetPlayer(ID);
            if (player != null)
            {
                player.Unload();
                _players.Remove(ID);
                _isSnapshotDirty = true;
            }
        }

        public void UnloadAll()
        {
            foreach (var kv in _players)
                kv.Value.Unload();
            _players.Clear();
            _isSnapshotDirty = true;
        }

        public override void Dispose()
        {
            LoadDispatcher.Clear();
            base.Dispose();
        }

        public void Destroy()
        {
            UnloadAll();
        }

        public void LogAllInfo()
        {
            if (DefineConfig.DEBUG)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.AppendLine("Manager Info:");
                foreach (var info in _players)
                {
                    info.Value.GetRunInfo(sb);
                }
                Log.Normal(sb.ToString());
                sb.Clear();
            }
        }
        #endregion

        #region protected
        protected override void Init()
        {
            UnionRegister.RegisterAll();
            base.Init();
        }

        protected override void InitFinish()
        {
            _cacheLastCheckTime = 0f;
            _playerLastCheckTime = 0f;
            LoadDispatcher.MarkMainThread();
            _isInitFinish = true;
            Log.Normal("[Manager] Init Finish!");
        }
        #endregion

        #region private
        private void UpdateFirst(float deltaTime)
        {
            if (!_isInitFinish) { return; }
            if (_isSnapshotDirty)
            {
                _playerSnapshot.Clear();
                _playerSnapshot.AddRange(_players.Values);
                _isSnapshotDirty = false;
            }
            for (int i = 0; i < _playerSnapshot.Count; i++)
                _playerSnapshot[i].Update(deltaTime);
        }

        private void UpdateSecond(float deltaTime)
        {
            LoadDispatcher.Pump();

            CheckExpireSourceData(deltaTime);
            CheckPlayerValid(deltaTime);
        }

        private Player GetPlayer(int ID)
        {
            if (_players.TryGetValue(ID, out Player player))
                return player;
            return null;
        }

        private Player GetPlayer(Transform transform)
        {
            if (transform == null) { return null; }
            return GetPlayer(FindTool.GetRuntimeId(transform));
        }

        /// <summary>
        /// 清理长期未使用的原数据
        /// </summary>
        private void CheckExpireSourceData(float deltaTime)
        {
            _cacheLastCheckTime += deltaTime;
            if (_cacheLastCheckTime >= Const.CONFIGCACHE_CHECK_INTERVAL)
            {
                _cacheLastCheckTime = 0f;
                ConfigCache.Instance.AutoUnload();
            }
        }

        private void CheckPlayerValid(float deltaTime)
        {
            _playerLastCheckTime += deltaTime;
            if (_playerLastCheckTime >= Const.AUTO_CHECK_PLAYER_VALID_INTERVAL)
            {
                _invalidPlayers.Clear();
                foreach (var kv in _players)
                    if (!kv.Value.TargetValid)
                        _invalidPlayers.Add(kv.Key);

                if (_invalidPlayers.Count > 0)
                    ClearInvalidPlayer();
                _playerLastCheckTime = 0f;
            }
        }

        private void ClearInvalidPlayer()
        {
            if (_invalidPlayers.Count <= 0) { return; }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("[Manager] player target is invalid!");
            for (int i = _invalidPlayers.Count - 1; i >= 0; i--)
            {
                int key = _invalidPlayers[i];
                if (_players.TryGetValue(key, out Player player))
                    player.GetRunInfo(sb);
                Unload(key);
            }
            Log.Err(sb.ToString());
            _invalidPlayers.Clear();
        }
        #endregion

        #region UNITY_EDITOR
#if UNITY_EDITOR
        public int Load(GameObject gameObject, DataEntity dataEntity)
        {
            if (gameObject == null) { return Const.INVALID_RUNTIME_ID; }

            return Load(gameObject.transform, dataEntity);
        }

        public int Load(Transform transform, DataEntity dataEntity)
        {
            Player player = GetPlayer(transform);
            if (player == null)
            {
                player = new Player(transform, dataEntity, _logicFactory, _transformResolver);
                _players.Add(player.Id, player);
                _isSnapshotDirty = true;
            }
            else
                player.RefreshData(dataEntity);

            return player.Id;
        }
#endif
        #endregion
    }
}
