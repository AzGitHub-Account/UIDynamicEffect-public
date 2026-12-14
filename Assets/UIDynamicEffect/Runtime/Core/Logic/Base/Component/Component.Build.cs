using UnityEngine;
using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    public partial class Component
    {
        public bool TryBuild(ParseContext context, DataComponent dataComponent)
        {
            if (dataComponent == null)
            {
                context.Report.Error(
                    ParseIssueKind.NullArgument,
                    context.RootName,
                    nameof(Component),
                    "dataComponent is null"
                );
                return false;
            }

            if (!IsClean)
            {
                context.Report.Error(
                    ParseIssueKind.DirtyTarget,
                    context.RootName,
                    nameof(Component),
                    $"Component is dirty (behaviours={_behaviours.Count})"
                );
                return false;
            }

            Transform transform = context.Resolve(dataComponent.Path);
            if (transform == null)
            {
                context.Report.Warning(
                    ParseIssueKind.TransformMissing,
                    $"{context.RootName}/{dataComponent.Path}",
                    nameof(Component),
                    $"missing transform, skip component build, root={context.RootName} path={dataComponent.Path} data={dataComponent.GetType().Name}"
                );
                // return false;
                // 依赖的transform为空, 跳过本条Component的构建
                return true;
            }

            Parse(transform, dataComponent);

            List<DataBehaviour> children = dataComponent.DataBehaviours;
            if (children == null) { return true; }

            for (int i = 0; i < children.Count; i++)
            {
                DataBehaviour dataBehaviour = children[i];
                if (dataBehaviour == null)
                {
                    context.Report.Error(
                        ParseIssueKind.NullArgument,
                        $"{context.RootName}/{dataComponent.Path}",
                        nameof(Component),
                        $"DataBehaviours[{i}] is null"
                    );
                    return false;
                }

                if (!context.Factory.TryCreateBehaviour(dataBehaviour, out Behaviour behaviour))
                {
                    context.Report.Error(
                        ParseIssueKind.FactoryNotRegistered,
                        $"{context.RootName}/{dataComponent.Path}",
                        nameof(Behaviour),
                        $"Unregistered Behaviour logic type: {dataBehaviour.GetType().Name}"
                    );
                    return false;
                }

                if (!context.Factory.IsRegistered(dataBehaviour))
                {
                    context.Report.Warning(
                        ParseIssueKind.FactoryDegraded,
                        $"{context.RootName}/{dataComponent.Path}",
                        nameof(Behaviour),
                        "Unregistered, degraded BehaviourNormal"
                    );
                }

                if (!TryAddBehaviour(behaviour, context))
                    return false;

                if (!behaviour.TryBuild(context, dataBehaviour, transform))
                    return false;
            }
            return true;
        }

        public bool TryAddBehaviour(Behaviour behaviour, ParseContext context)
        {
            if (behaviour == null)
            {
                context.Report.Error(
                    ParseIssueKind.NullArgument,
                    _dataComponent?.Path,
                    nameof(Component),
                    "try add null Behaviour"
                );
                return false;
            }
            if (_behaviours.Contains(behaviour))
            {
                context.Report.Error(
                    ParseIssueKind.DuplicateChild,
                    _dataComponent?.Path,
                    nameof(Behaviour),
                    $"already exists Behaviour {behaviour.GetType().Name}"
                );
                return false;
            }
            _behaviours.Add(behaviour);
            return true;
        }

        public void Release()
        {
            for (int i = _behaviours.Count - 1; i >= 0; i--)
                _behaviours[i].Release();

            _behaviours.Clear();
            UnionFactory.RecycleComponent(this);
        }
    }
}