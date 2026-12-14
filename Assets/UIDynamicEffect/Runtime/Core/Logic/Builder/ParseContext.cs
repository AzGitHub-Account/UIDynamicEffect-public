using UnityEngine;

namespace UIDynamicEffect.Runtime
{
    /// <summary>
    /// 负责逻辑层在解析路径上的信息收集
    /// </summary>
    public sealed class ParseContext
    {
        public Transform Root { get; private set; }
        public int RootId { get; private set; }
        public string RootName { get; private set; }
        public ParseReport Report { get; private set; }
        public ILogicFactory Factory { get; private set; }
        public ITransformResolver Resolver { get; private set; }

        // 复用: Builder持有一个实例, 每次构建前Reset, 避免每次Load分配
        internal void Setup(Transform root, int rootId, ParseReport report, ILogicFactory factory, ITransformResolver resolver)
        {
            Root = root;
            RootId = rootId;
            RootName = root.name;
            Report = report;
            Factory = factory;
            Resolver = resolver;
        }

        public Transform Resolve(string path)
            => string.IsNullOrEmpty(path) ? null : Resolver.Resolve(RootId, path);
    }
}