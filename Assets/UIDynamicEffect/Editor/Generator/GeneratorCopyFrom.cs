// 生成Data的Clone方法


using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    /// <summary>
    /// 生成 CopyFromExtensions.cs 文件
    /// </summary>
    public static class GeneratorCopyFrom
    {
        public static void Generate()
        {
            Start();
        }

        private static void Start()
        {
            List<CopyFromInfo> allInfos = GetAllInfos();
            allInfos.Sort((a, b) => string.Compare(a.Self, b.Self, StringComparison.OrdinalIgnoreCase));
            string context = GetContext(allInfos);
            FileOperation.Write2File(ConstEditor.Path.PATH_COPYFROM, context);

            AssetDatabase.ImportAsset(ConstEditor.Path.PATH_COPYFROM);
            AssetDatabase.Refresh();
        }

        private static List<CopyFromInfo> GetAllInfos()
        {
            List<CopyFromInfo> context = new List<CopyFromInfo>();
            var datas = TypeCache.GetTypesWithAttribute<MessagePack.MessagePackObjectAttribute>();
            Type _base = typeof(IData);
            Type _list = typeof(List<>);
            foreach (var data in datas)
            {
                if (_base.IsAssignableFrom(data))
                {
                    List<string> Fields = new List<string>();
                    Dictionary<string, Type> Lists = new Dictionary<string, Type>();
                    CopyFromInfo info = new CopyFromInfo()
                    {
                        Self = data.Name,
                        Base = (data.BaseType != null
                            && !data.BaseType.IsInterface
                            && !data.BaseType.Name.StartsWith("I")
                            && data.BaseType != typeof(System.Object))
                            ? data.BaseType.Name
                            : "",
                        Fields = Fields,
                        Lists = Lists
                    };
                    FieldInfo[] fields = data.GetFields(BindingFlags.Public |
                        BindingFlags.NonPublic |
                        BindingFlags.Instance |
                        BindingFlags.DeclaredOnly);
                    foreach (FieldInfo field in fields)
                    {
                        var key = field.GetCustomAttribute<MessagePack.KeyAttribute>();
                        if (key == null) continue;
                        // List<DataBase>部分不在这里处理
                        Type t = field.FieldType;
                        if (t.IsGenericType &&
                            t.GetGenericTypeDefinition() == _list &&
                            _base.IsAssignableFrom(t.GetGenericArguments()[0]))
                        { Lists.Add(field.Name, t.GetGenericArguments()[0]); }
                        else
                            Fields.Add(field.Name);
                    }
                    context.Add(info);
                }
            }
            return context;
        }

        private static string GetContext(List<CopyFromInfo> allInfos)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Language_Editor.Str_Auto_Generate_Tip);
            sb.AppendLine("\n");
            sb.AppendLine("namespace UIDynamicEffect.Runtime");
            sb.AppendLine("{");
            foreach (var info in allInfos)
            {
                bool isBase = string.IsNullOrEmpty(info.Base);
                string tag = isBase ? "virtual" : "override";
                sb.AppendLine($"\tpublic partial class {info.Self}");
                sb.AppendLine("\t{");
                sb.AppendLine($"\t\tpublic {tag} void Clone(IData source)");
                sb.AppendLine("\t\t{");

                if (!isBase)
                    sb.AppendLine("\t\t\tbase.Clone(source);");

                var Lists = info.Lists;
                var Fields = info.Fields;
                if (Lists.Count > 0 || Fields.Count > 0)
                {
                    sb.AppendLine($"\t\t\tif (source is {info.Self} s)");
                    sb.AppendLine("\t\t\t{");

                    if (Fields.Count > 0)
                        foreach (var field in info.Fields)
                            sb.AppendLine($"\t\t\t\t{field} = s.{field};");

                    if (Lists.Count > 0)
                        foreach (var list in Lists)
                        {
                            string name = list.Value.Name;
                            sb.AppendLine($"\t\t\t\tif ({list.Key}.Count > 0)");
                            sb.AppendLine("\t\t\t\t{");
                            sb.AppendLine("\t\t\t\t\tLog.Err(\"[CopyFrom] The List was reused, but it wasn't cleared.\");");
                            sb.AppendLine($"\t\t\t\t\t{list.Key}.Clear();");
                            sb.AppendLine("\t\t\t\t}");
                            sb.AppendLine($"\t\t\t\tfor (int i = 0; i < s.{list.Key}.Count; i++)");
                            sb.AppendLine("\t\t\t\t{");
                            sb.AppendLine($"\t\t\t\t\tvar source{name} = s.{list.Key}[i];");
                            sb.AppendLine($"\t\t\t\t\tvar data{name} = UnionFactory.Clone{name}(source{name});");
                            sb.AppendLine($"\t\t\t\t\t{list.Key}.Add(data{name});");
                            sb.AppendLine("\t\t\t\t}");
                        }

                    sb.AppendLine("\t\t\t}");
                }
                sb.AppendLine("\t\t}\n\t}");
            }
            sb.AppendLine("}");
            return sb.ToString();
        }

        private struct CopyFromInfo
        {
            public string Self;
            public string Base;
            public List<string> Fields;
            public Dictionary<string, Type> Lists;
        }
    }
}