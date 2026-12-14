using System.Collections.Generic;


namespace UIDynamicEffect.Runtime
{
    public partial class Entity
    {
        public bool TryBuild(ParseContext context, DataEntity dataEntity)
        {
            if (dataEntity == null)
            {
                context.Report.Error(
                    ParseIssueKind.NullArgument,
                    context.RootName,
                    nameof(Entity),
                    "dataEntity is null"
                );
                return false;
            }
            if (!IsClean)
            {
                context.Report.Error(
                    ParseIssueKind.DirtyTarget,
                    context.RootName,
                    nameof(Entity),
                    $"Entity is dirty (members={_members.Count}, names={_dicMemberNames.Count}), reject duplicate build"
                );
                return false;
            }

            Parse(dataEntity, context.RootName);

            List<DataMember> dataMembers = dataEntity.DataMembers;
            if (dataMembers == null) { return true; }

            for (int i = 0; i < dataMembers.Count; i++)
            {
                DataMember dataMember = dataMembers[i];
                if (dataMember == null)
                {
                    context.Report.Error(
                        ParseIssueKind.NullArgument,
                        context.RootName,
                        nameof(Entity),
                        $"DataMembers[{i}] is null"
                    );
                    return false;
                }

                if (!context.Factory.TryCreateMember(dataMember, out Member member))
                {
                    context.Report.Error(
                        ParseIssueKind.FactoryNotRegistered,
                        dataMember.Name,
                        nameof(Member),
                        $"Unregistered Member type: {dataMember.GetType().Name}"
                    );
                    return false;
                }

                if (!context.Factory.IsRegistered(dataMember))
                {
                    context.Report.Warning(
                        ParseIssueKind.FactoryNotRegistered,
                        dataMember.Name,
                        nameof(Member),
                        $"Unregistered Member type: {dataMember.GetType().Name}"
                    );
                }

                if (!TryAddMember(member, dataMember.Name, context))
                    return false;

                if (!member.TryBuild(context, dataMember))
                    return false;
            }
            return true;
        }

        public void Release()
        {
            for (int i = _members.Count - 1; i >= 0; i--)
                _members[i].Release();

            _members.Clear();
            _dicMemberNames.Clear();
            UnionFactory.RecycleEntity(this);       // 内部会触发Recycle
        }

        public bool TryAddMember(Member member, string memberName, ParseContext context)
        {
            if (member == null)
            {
                context.Report.Error(
                    ParseIssueKind.NullArgument,
                    context.RootName,
                    nameof(Entity),
                    "try add null member "
                );
                return false;
            }

            if (_dicMemberNames.ContainsKey(memberName))
            {
                context.Report.Error(
                    ParseIssueKind.DuplicateName,
                    context.RootName,
                    nameof(Member),
                    $"Duplicate member name: {memberName} " +
                    $"(already exists {_dicMemberNames[memberName].GetType().Name}, " +
                    $"try add {member.GetType().Name}) "
                );
                context.Factory.RecycleMember(member);
                return false;
            }
            _members.Add(member);
            _dicMemberNames.Add(memberName, member);
            return true;
        }
    }
}