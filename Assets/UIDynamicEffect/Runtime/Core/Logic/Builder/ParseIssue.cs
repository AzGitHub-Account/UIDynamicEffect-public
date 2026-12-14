


namespace UIDynamicEffect.Runtime
{
    public enum ParseIssueKind
    {
        NullArgument,           // 入参为空
        DirtyTarget,            // 目标非空 (IsClean == false)
        FactoryNotRegistered,   // 工厂未注册对应类型
        FactoryDegraded,        // 工厂降级为基类
        DuplicateName,          // 成员重名
        DuplicateChild,         // 子项重复挂载
        TransformMissing,       // 路径对应节点查找失败
        TypeMismatch,           // 数据类型与逻辑类型不匹配
    }

    public readonly struct ParseIssue
    {
        public readonly ParseIssueKind Kind;
        /// <summary>
        /// 节点路径
        /// </summary>
        public readonly string DataPath;
        /// <summary>
        /// 产生问题的节点类型名
        /// </summary>
        public readonly string NodeType;
        public readonly string Message;

        public ParseIssue(ParseIssueKind kind, string dataPath, string nodeType, string message)
        {
            Kind = kind;
            DataPath = dataPath;
            NodeType = nodeType;
            Message = message;
        }

        public override string ToString()
            => $"[{Kind}] path={DataPath} node={NodeType} : {Message}";
    }
}