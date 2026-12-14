using System;
using UnityEditor;
using System.Reflection;
using System.Collections.Generic;
using System.Text;
using UIDynamicEffect.Runtime;

namespace UIDynamicEffect.Editor
{
    public static class GeneratorUnionConfig
    {
        [MenuItem("动效编辑器/更新配置文件")]
        public static void UIDynamicEffectConfigFileGenerator()
        {
            if (!EditorUtility.DisplayDialog(
                "更新配置文件",
                "是否确认更新配置文件",
                Language_Editor.Str_Confirm,
                Language_Editor.Str_Cancel
            ))
                return;
            // 更新MessagePack Union相关
            //    * UnionConfig.cs
            UnionGenerator();
            // 更新Behaviour相关文件
            //    * BehaviourPopup.cs
            GeneratorBehaviourPop.Generate();
            // 更新CopyFrom文件
            //    * GeneratorCopyFrom.cs
            GeneratorCopyFrom.Generate();
        }

        public static void UnionGenerator()
        {
            SortedDictionary<string, SortedDictionary<string, int>> unions;
            SortedDictionary<string, SortedDictionary<string, Type>> bindInfos;
            CollectUnions(out unions, out bindInfos);
            var text = GetContent(unions, bindInfos);

            try
            {
                FileOperation.Write2File(ConstEditor.Path.PATH_UNION_CONFIG, text);

                AssetDatabase.Refresh();
            }
            catch (Exception e)
            {
                Log.Err($"[GeneratorUnionAttribute] Union 文件生成失败.\n{e}");
            }
        }

        const string Space = "UIDynamicEffect";
        private static void CollectUnions(out SortedDictionary<string, SortedDictionary<string, int>> unions,
            out SortedDictionary<string, SortedDictionary<string, Type>> bindInfos)
        {
            unions = new SortedDictionary<string, SortedDictionary<string, int>>();
            bindInfos = new SortedDictionary<string, SortedDictionary<string, Type>>();

            SortedDictionary<string, int> unionSub;
            SortedDictionary<string, Type> bindSub;

            var types = TypeCache.GetTypesWithAttribute<MessagePackIdAttribute>();

            foreach (var t in types)
            {
                if (t.Namespace.StartsWith(Space))
                {
                    var attribute = t.GetCustomAttribute<MessagePackIdAttribute>();
                    var bind = t.GetCustomAttribute<MessagePackBindLogicAttribute>();

                    bool isbase = attribute.Parent == null;
                    string basename = isbase ? t.Name : attribute.Parent.Name;

                    unionSub = null;
                    if (!unions.TryGetValue(basename, out unionSub))
                    {
                        unionSub = new SortedDictionary<string, int>();
                        unions.Add(basename, unionSub);
                    }
                    if (!isbase)
                        unionSub.Add(t.Name, attribute.Id);

                    bindSub = null;
                    if (bind != null)
                    {
                        bool _isbase = bind.Base == null;
                        string _basename = _isbase ? bind.Bind.Name : bind.Base.Name;
                        if (!bindInfos.TryGetValue(_basename, out bindSub))
                        {
                            bindSub = new SortedDictionary<string, Type>();
                            bindInfos.Add(_basename, bindSub);
                        }
                        if (!_isbase)
                            bindSub.Add(t.Name, bind.Bind);
                    }

                    unionSub = null;
                    bindSub = null;
                }
            }
        }

        private static string GetContent(SortedDictionary<string, SortedDictionary<string, int>> unions,
            SortedDictionary<string, SortedDictionary<string, Type>> bindInfos)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(Language_Editor.Str_Auto_Generate_Tip);
            sb.AppendLine();
            sb.AppendLine("using MessagePack;");
            sb.AppendLine();
            sb.AppendLine("namespace UIDynamicEffect.Runtime");
            sb.AppendLine("{");

            GetUnionText(sb, unions);

            sb.AppendLine();
            GetBindInfoText(sb, bindInfos);

            sb.AppendLine("}");

            return sb.ToString();
        }

        private static void GetUnionText(StringBuilder sb, SortedDictionary<string, SortedDictionary<string, int>> unions)
        {
            foreach (var sub in unions)
            {
                foreach (var _kv in sub.Value)
                {
                    var ID = _kv.Value;
                    var name = _kv.Key;
                    // sb.AppendLine($"\t[Union({ID}, typeof({name}))]");
                    sb.AppendLine($"\t[UnionTag(typeof({name}), {ID})]");
                }
                sb.AppendLine($"\tpublic abstract partial class {sub.Key} {{ }}");
                sb.Append("\n\n");
            }
        }

        private static void GetBindInfoText(StringBuilder sb, SortedDictionary<string, SortedDictionary<string, Type>> bindInfos)
        {
            sb.AppendLine("\tpublic static class UnionRegister");
            sb.AppendLine("\t{");

            sb.AppendLine("\t\tpublic static void RegisterAll()");
            sb.AppendLine("\t\t{");
            foreach (var bindInfo in bindInfos)
                sb.AppendLine($"\t\t\tRegister{bindInfo.Key}();");
            sb.AppendLine("\t\t}");

            Type tBehaviour = typeof(Runtime.Behaviour);
            // Type tBehaviourNormal = typeof(Runtime.BehaviourNormal);
            foreach (var bindInfo in bindInfos)
            {
                sb.AppendLine();
                sb.AppendLine($"\t\tprivate static void Register{bindInfo.Key}()");
                sb.AppendLine("\t\t{");
                foreach (var kv in bindInfo.Value)
                {
                    Type type = kv.Value;
                    // if (tBehaviour.IsAssignableFrom(type) && type != tBehaviourNormal)
                    if (tBehaviour.IsAssignableFrom(type))
                        sb.AppendLine($"\t\t\tUnionFactory.RegisterBehaviour<{kv.Key}, {type.Name}>();");
                    else
                        sb.AppendLine($"\t\t\tUnionFactory.Register<{kv.Key}, {type.Name}>();");
                }
                sb.AppendLine("\t\t}");
            }

            sb.AppendLine("\t}");
        }
    }
}