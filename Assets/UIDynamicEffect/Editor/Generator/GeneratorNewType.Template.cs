using System.Text;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public static class GeneratorNewTypeTemplate
    {
        public static void GenerateBehaviour(StringBuilder sb, string name, string data_name, bool isTween, string path)
        {
            string base_name = isTween ? "TweenBehaviour" : "InstantBehaviour";
            sb.Clear();
            sb.AppendLine("using UnityEngine;\n\n");
            sb.AppendLine("namespace UIDynamicEffect.Runtime");
            sb.AppendLine("{");
            sb.AppendLine($"\tpublic class {name} : {base_name}<{data_name}>");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tprotected override void OnParseTyped(Transform transform, {data_name} data)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t\t// TODO: 取组件, 如 _target = transform.GetComponent<Graphic>();");
            sb.AppendLine("\t\t}");
            sb.AppendLine();
            sb.AppendLine("\t\tprotected override void OnEnter() { }");
            sb.AppendLine("\t\tprotected override void OnExit() { }");
            if (isTween)
            {
                sb.AppendLine();
                sb.AppendLine("\t\tprotected override void OnProgress(float normalized)");
                sb.AppendLine("\t\t{");
                sb.AppendLine("\t\t\t// TODO: normalized 可直接当进度使用");
                sb.AppendLine("\t\t\t// from(0) -> to(1), 注意: 值为经配置曲线采样过的点,可能 <0 || > 1");
                sb.AppendLine("\t\t}");
            }
            sb.AppendLine();
            sb.AppendLine("\t\tprotected override void OnRelease() { }");
            sb.AppendLine("\t}");
            sb.Append("}");

            FileOperation.Write2File(path, sb.ToString());
            sb.Clear();
        }

        public static void GenerateDataBehaviour(StringBuilder sb, string name, string logic_name, string field_name, string path)
        {
            sb.Clear();
            sb.AppendLine("using MessagePack;");
            sb.AppendLine("using UnityEngine;");
            sb.AppendLine("\n");
            sb.Append("namespace UIDynamicEffect.Runtime");
            sb.AppendLine("\n{");
            sb.AppendLine("\t[MessagePackObject]");
            sb.AppendLine("#if UNITY_EDITOR");
            sb.AppendLine($"\t[MessagePackId(RegistryId._Behaviour.{field_name}, typeof(DataBehaviour))]");
            sb.AppendLine($"\t[MessagePackBindLogic(typeof({logic_name}), typeof(Behaviour))]");
            sb.AppendLine($"\t[BehaviourPopup(LanguageAttributeTag._Behaviour.{field_name})]");
            sb.AppendLine("#endif");
            sb.AppendLine("\t[System.Serializable]");
            sb.AppendLine($"\tpublic partial class {name} : DataBehaviourNormal");
            sb.AppendLine("\t{");
            sb.AppendLine("\n\n\t\tprotected override void OnRecycle()");
            sb.AppendLine("\t\t{\n\n\t\t}\n\t}\n}");

            FileOperation.Write2File(path, sb.ToString());
            sb.Clear();
        }

        public static void GenerateComponent(StringBuilder sb, string name, string dataName, string path)
        {
            sb.Clear();
            sb.AppendLine("using UnityEngine;\n\n");
            sb.AppendLine("namespace UIDynamicEffect.Runtime\n{");
            sb.AppendLine($"\tpublic class {name} : ComponentNormal");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tprivate {dataName} _{dataName};");
            sb.AppendLine("\n\t\tprotected override void OnParse(Transform transform, DataComponent dataComponent)");
            sb.AppendLine("\t\t{\n\t\t\tbase.OnParse(transform, dataComponent);");
            sb.AppendLine($"\t\t\t_{dataName} = GetParseData<{dataName}>();");
            sb.AppendLine("\t\t}");
            sb.AppendLine("\t\tprotected override void OnUpdate(float time) { }");
            sb.AppendLine("\t\tprotected override void OnRecycle() { }");
            sb.AppendLine("\t}\n}");

            FileOperation.Write2File(path, sb.ToString());
            sb.Clear();
        }

        public static void GenerateDataComponent(StringBuilder sb, string name, string logic_name, string field_name, string path)
        {
            sb.Clear();
            sb.AppendLine("using MessagePack;");
            sb.AppendLine("using UnityEngine;\n");
            sb.AppendLine("namespace UIDynamicEffect.Runtime\n{");
            sb.AppendLine("\t[MessagePackObject]");
            sb.AppendLine($"\t[MessagePackId(RegistryId._Component.{field_name}, typeof(DataComponent))]");
            sb.AppendLine($"\t[MessagePackBindLogic(typeof({logic_name}), typeof(Component))]");
            sb.AppendLine($"\tpublic partial class {name} : DataComponentNormal");
            sb.AppendLine("\t{");
            sb.AppendLine("\n\n\t\tprotected override void OnRecycle()");
            sb.AppendLine("\t\t{\n\n\t\t}\n\t}\n}");

            FileOperation.Write2File(path, sb.ToString());
            sb.Clear();
        }

        /*
        public static void GenerateMember(StringBuilder sb, string name, string dataName, string path)
        {
            sb.Clear();
            sb.Clear();
        }

        public static void GenerateDataMember(StringBuilder sb, string name, string logic_name, string field_name, string path)
        {
            sb.Clear();
            sb.Clear();
        }
        */
    }
}