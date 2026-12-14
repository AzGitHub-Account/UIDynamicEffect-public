using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UIDynamicEffect.Runtime;

namespace UIDynamicEffect.Editor
{
    /// <summary>
    /// 生成 BehaviourPopup.cs 文件
    /// </summary>
    public class GeneratorBehaviourPop
    {
        private const string Space = "UIDynamicEffect";
        public static void Generate()
        {
            List<string[]> infos = new List<string[]>();
            StringBuilder sb = new StringBuilder();
            var types = UnityEditor.TypeCache.GetTypesWithAttribute<BehaviourPopupAttribute>();
            foreach (var t in types)
            {
                if (t.Namespace.StartsWith(Space))
                {
                    var attribute = t.GetCustomAttribute<BehaviourPopupAttribute>();
                    string[] tmp = new string[2] { attribute.Name, t.Name };
                    infos.Add(tmp);
                }
            }
            infos.Sort((a, b) => string.Compare(a[1], b[1], StringComparison.OrdinalIgnoreCase));

            // sb.AppendLine("// 此文件自动生成.\n\n\n");
            sb.AppendLine($"{Language_Editor.Str_Auto_Generate_Tip}\n\n");
            sb.AppendLine("using UIDynamicEffect.Runtime;\n\n");
            sb.AppendLine("namespace UIDynamicEffect.Editor\n{");
            sb.AppendLine("\tpublic static class BehaviourPopup\n\t{");
            // PopupName : string[]
            sb.AppendLine("\t\tpublic static readonly string[] PopupName = new string[]\n\t\t{");
            for (int i = 0; i < infos.Count; i++)
            {
                var info = infos[i];
                sb.AppendLine($"\t\t\t\"{info[0]}\",");
            }
            sb.AppendLine("\t\t};");

            // GetDataBehaviour(int Index) :DataBehaviour
            sb.AppendLine("\t\tpublic static DataBehaviour GetDataBehaviour(int Index)\n\t\t{");
            sb.AppendLine("\t\t\tswitch (Index)\n\t\t\t{");
            for (int i = 0; i < infos.Count; i++)
            {
                sb.AppendLine($"\t\t\t\tcase {i}: return Pool.Instance.Get<{infos[i][1]}>();");
            }
            sb.AppendLine("\t\t\t}");
            sb.AppendLine("\t\t\treturn null;");
            sb.AppendLine("\t\t}");

            // GetDataBehaviourDesc(System.Type t) :string
            sb.AppendLine("\t\tpublic static string GetDataBehaviourDesc(System.Type t)\n\t\t{");
            sb.AppendLine("\t\t\tswitch (t.Name)\n\t\t\t{");
            for (int i = 0; i < infos.Count; i++)
            {
                sb.AppendLine($"\t\t\t\tcase \"{infos[i][1]}\": return PopupName[{i}];");
            }
            sb.AppendLine("\t\t\t}");
            sb.AppendLine("\t\t\treturn \"Unknown\";");
            sb.AppendLine("\t\t}");

            sb.AppendLine("\t}");
            sb.AppendLine("}");

            string path = ConstEditor.Path.PATH_BEHAVIOUR_TAG_PATH;
            FileOperation.Write2File(path, sb.ToString());
            UnityEditor.AssetDatabase.Refresh();
        }
    }
}