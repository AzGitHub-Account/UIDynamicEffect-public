using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public sealed class LogicGraphBuilder
    {
        private readonly ILogicFactory _factory;
        private readonly ITransformResolver _resolver;
        private readonly ParseContext _context = new ParseContext();
        private readonly ParseReport _report = new ParseReport();

        public LogicGraphBuilder(ILogicFactory factory, ITransformResolver resolver)
        {
            _factory = factory;
            _resolver = resolver;
        }

        public bool TryBuild(DataEntity dataEntity, Transform root, out Entity entity, out ParseReport report)
        {
            entity = null;
            _report.Reset();
            report = _report;

            if (dataEntity == null || root == null)
            {
                _report.Error(
                    ParseIssueKind.NullArgument,
                    root == null ? "<null-root>" : root.name,
                    nameof(LogicGraphBuilder),
                    $"param is null: dataEntity={dataEntity == null}, root={root == null}"
                );
                return false;
            }

            int rootId = FindTool.GetRuntimeId(root);
            _context.Setup(root, rootId, _report, _factory, _resolver);

            if (!_factory.TryCreateEntity(dataEntity, out entity))
            {
                _report.Error(
                    ParseIssueKind.FactoryNotRegistered,
                    root.name, nameof(Entity),
                    $"Unknown Entity type: {dataEntity.GetType().Name}"
                );
                return false;
            }

            if (!_factory.IsRegistered(dataEntity))
            {
                _report.Warning(
                    ParseIssueKind.FactoryDegraded,
                    root.name,
                    nameof(Entity),
                    "Unkonwn, degraded EntityNormal"
                );
            }

            FindTool.Mark(root, rootId);
            try
            {
                if (!entity.TryBuild(_context, dataEntity))
                {
                    entity.Release();
                    entity = null;
                    return false;
                }
                entity.SetId(rootId);
                return true;
            }
            finally
            {
                FindTool.ClearMark(rootId);
            }
        }

        public void Release(Entity entity)
        {
            if (entity == null) { return; }
            entity.Release();
        }
    }
}