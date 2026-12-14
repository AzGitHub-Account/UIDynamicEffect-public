using UnityEditor;
using UIDynamicEffect.Runtime;
using System.Collections.Generic;


namespace UIDynamicEffect.Editor
{
    public static class DataValidation
    {
        static void _DataValidation()
        {

        }

        private static readonly List<int> _invalidMembers = new List<int>();
        private static readonly List<int> _invalidComponents = new List<int>();
        private static readonly List<int> _invalidBehaviours = new List<int>();
        /// <summary>
        /// 过滤掉空数据
        /// </summary>
        /// <param name="dataEntity"></param>
        public static void FilterValidData(DataEntity dataEntity)
        {
            var members = dataEntity.DataMembers;
            _invalidMembers.Clear();
            for (int i = members.Count - 1; i >= 0; i--)
                if (members[i] == null)
                    _invalidMembers.Add(i);
                else
                    FilterMember(members[i]);

            for (int i = 0; i < _invalidMembers.Count; i++)
                members.RemoveAt(_invalidMembers[i]);

            _invalidMembers.Clear();
        }

        private static void FilterMember(DataMember dataMember)
        {
            var components = dataMember.DataComponents;
            _invalidComponents.Clear();
            for (int i = components.Count - 1; i >= 0; i--)
                if (components[i] == null)
                    _invalidComponents.Add(i);
                else
                    FilterComponent(components[i]);

            for (int i = 0; i < _invalidComponents.Count; i++)
                components.RemoveAt(_invalidComponents[i]);

            _invalidComponents.Clear();
        }

        private static void FilterComponent(DataComponent dataComponent)
        {
            var behaviours = dataComponent.DataBehaviours;
            _invalidBehaviours.Clear();
            for (int i = behaviours.Count - 1; i >= 0; i--)
                if (behaviours[i] == null)
                    _invalidBehaviours.Add(i);

            for (int i = 0; i < _invalidBehaviours.Count; i++)
                behaviours.RemoveAt(_invalidBehaviours[i]);

            _invalidBehaviours.Clear();
        }
    }
}