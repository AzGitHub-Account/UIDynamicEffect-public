using System.Collections.Generic;


namespace UIDynamicEffect.Runtime
{
    public partial class Member
    {
        public bool TryBuild(ParseContext context, DataMember dataMember)
        {
            if (dataMember == null)
            {
                context.Report.Error(
                    ParseIssueKind.NullArgument,
                    context.RootName,
                    nameof(Member),
                    "dataMember is null"
                );
                return false;
            }
            if (!IsClean)
            {
                context.Report.Error(
                    ParseIssueKind.DirtyTarget,
                    dataMember.Name,
                    nameof(Member),
                    $"Member is dirty (components={_components.Count})"
                );
                return false;
            }

            Parse(dataMember);

            List<DataComponent> children = dataMember.DataComponents;
            if (children == null) { return true; }

            for (int i = 0; i < children.Count; i++)
            {
                DataComponent dataComponent = children[i];
                if (dataComponent == null)
                {
                    context.Report.Error(
                        ParseIssueKind.NullArgument,
                        dataMember.Name,
                        nameof(Member),
                        $"DataComponents[{i}] is null"
                    );
                    return false;
                }
                if (!context.Factory.TryCreateComponent(dataComponent, out Component component))
                {
                    context.Report.Error(
                        ParseIssueKind.FactoryNotRegistered,
                        dataMember.Name,
                        nameof(Component),
                        $"Unregistered Component logic type: {dataComponent.GetType().Name}"
                    );
                    return false;
                }

                if (!context.Factory.IsRegistered(dataComponent))
                {
                    context.Report.Warning(
                        ParseIssueKind.FactoryNotRegistered,
                        dataMember.Name,
                        nameof(Component),
                        "Unregistered, use normal."
                    );
                }

                if (!TryAddComponent(component, context))
                    return false;

                if (!component.TryBuild(context, dataComponent))
                    return false;
            }
            return true;
        }

        public bool TryAddComponent(Component component, ParseContext context)
        {
            if (component == null)
            {
                context.Report.Error(
                    ParseIssueKind.NullArgument,
                    _dataMember?.Name,
                    nameof(Member),
                    "try add null component"
                );
                return false;
            }

            if (_components.Contains(component))
            {
                context.Report.Error(
                    ParseIssueKind.DuplicateChild,
                    _dataMember?.Name,
                    nameof(Member),
                    $"already exist component "
                );
                context.Factory.RecycleComponent(component);
                return false;
            }

            _components.Add(component);
            return true;
        }

        public void Release()
        {
            for (int i = _components.Count - 1; i >= 0; i--)
                _components[i].Release();

            _components.Clear();
            UnionFactory.RecycleMember(this);
        }
    }
}