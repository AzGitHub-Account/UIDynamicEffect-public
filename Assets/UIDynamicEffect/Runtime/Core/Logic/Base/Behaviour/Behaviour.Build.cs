using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public partial class Behaviour
    {
        public bool TryBuild(ParseContext context, DataBehaviour dataBehaviour, Transform transform)
        {
            if (dataBehaviour == null)
            {
                context.Report.Error(
                    ParseIssueKind.NullArgument,
                    context.RootName,
                    nameof(Behaviour),
                    "dataBehaviour is null"
                );
                return false;
            }
            if (transform == null)
            {
                // transform 判空在上层Component中已经执行过了, 不会构建到这里
                context.Report.Warning(
                    ParseIssueKind.NullArgument,
                    context.RootName,
                    nameof(Behaviour),
                    "transform is null"
                );
                return false;
            }

            Parse(transform, dataBehaviour);
            SetRootId(context.RootId);
            return true;
        }

        public void Release()
        {
            UnionFactory.RecycleBehaviour(this);
        }
    }
}