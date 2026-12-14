using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.Collections.Generic;
using System.Text;
using System;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    /// <summary>
    /// 添加到哪个层级
    /// </summary>
    public enum AddType
    {
        None,
        Behaviour,
        Component,
        Member,
    }

    public struct Display
    {
        public string Name;
        public string FieldName;
        public string Id;
        private readonly string _display => FieldName + " : " + Name + " : " + Id.ToString();

        public override string ToString()
        {
            return _display;
        }
    }

    public struct TagID
    {
        public Type Name;
        public Type ID;
        public string Prefix;
        public string LogicPath;
        public string DataPath;
    }

    public class GeneratorNewTypeWindow : EditorWindow
    {
        private static EditorWindow _window;
        [MenuItem("动效编辑器/添加新行为")]
        private static void Open()
        {
            SetSessionState(Key_AutoGenerateConfig, false);
            _window = GetWindow<GeneratorNewTypeWindow>();
            _window.Show(true);
            _window.Repaint();
            _window.minSize = new Vector2(400f, 350f);
            _window.titleContent = new GUIContent("添加新类型");
        }

        private void OnEnable()
        {
            _richStyle = new GUIStyle(EditorStyles.label) { richText = true };
            CollectTags();
        }

        private void OnDisable()
        {
            _stringBuilder.Clear();
            _richStyle = null;
        }

        private void OnDestroy()
        {
            if (GetBoolSessionState(Key_AutoGenerateConfig))
                if (EditorUtility.DisplayDialog(
                    Language_Editor.Str_Refresh_Config,
                    Language_Editor.Str_Check_Refresh_Config,
                    Language_Editor.Str_Confirm,
                    Language_Editor.Str_Cancel))
                { RefreshGenerateConfig(); }
        }

        private GUIStyle _richStyle = new GUIStyle();
        private const string STR_BEHAVIOUR_BASE_TWEEN = "行为有插值变化";
        private const string STR_BEHAVIOUR_BASE_INSTANT = "行为仅生命周期无插值";
        private AddType _addType = AddType.None;
        private List<Display> _currDisplay;
        private int _selectIndex = 0;
        private static readonly string[] _behaviourBaseType = new string[]
        {
            "-",
            STR_BEHAVIOUR_BASE_TWEEN,
            STR_BEHAVIOUR_BASE_INSTANT,
        };
        private int _behaviourBaseTypeSelect = 0;
        public void OnGUI()
        {
            EditorGUILayout.LabelField("*  数据与逻辑脚本生成器");
            EditorGUILayout.LabelField("*  使用说明: ");
            EditorGUILayout.TextField("*      1. 添加    <a href=\"Assets/UIDynamicEffect/Runtime/Core/" +
                "Registry/RegistryIds.cs\">RegistryId (点击此处将以默认IDE打开文件)</a>", _richStyle);
            EditorGUILayout.TextField("*      2. 添加    <a href=\"Assets/UIDynamicEffect/Runtime/Core/" +
                "Registry/LanguageAttributeTag.cs\">LanguageAttributeTag (点击此处将以默认IDE打开文件)</a>", _richStyle);
            EditorGUILayout.LabelField("*     两个文件中要<color=#FFFF00>字段名相同</color>才会被本生成器识别为有效类型", _richStyle);
            EditorGUILayout.LabelField("*  添加完成后在本窗口选择相关类型后点击 \"生成\" 按钮");
            EditorGUILayout.LabelField("** 注意: 生成完成后需要手动点击 \"更新配置文件\" 按钮");
            var addType = (AddType)EditorGUILayout.EnumPopup(Language_Editor.Str_SelectDataType, _addType);
            if (addType != _addType)
            {
                _addType = addType;
                _selectIndex = 0;
            }

            EditorGUI.BeginChangeCheck();
            if (_addType != AddType.None)
            {
                if (_displayInfos.TryGetValue(addType, out _currDisplay))
                {
                    string[] popup_type = new string[_currDisplay.Count];
                    for (int i = 0; i < _currDisplay.Count; i++)
                        popup_type[i] = _currDisplay[i].ToString();
                    _selectIndex = EditorGUILayout.Popup(Language_Editor.Str_Select_Type, _selectIndex, popup_type);

                    if (_selectIndex < _currDisplay.Count)
                    {
                        if (addType == AddType.Behaviour)
                        {
                            _behaviourBaseTypeSelect = EditorGUILayout.Popup(Language_Editor.Str_UseTween, _behaviourBaseTypeSelect, _behaviourBaseType);
                        }
                        if (addType != AddType.Behaviour || (addType == AddType.Behaviour && _behaviourBaseTypeSelect > 0))
                        {
                            Display display = _currDisplay[_selectIndex];
                            TagID tagID = _tagIDInfos[_addType];
                            string logic_name = tagID.Prefix + display.FieldName;
                            string data_name = "Data" + tagID.Prefix + display.FieldName;

                            EditorGUILayout.LabelField(Language_Editor.Str_Script_Name_Preview);
                            EditorGUILayout.LabelField("逻辑层: " + logic_name);

                            EditorGUILayout.LabelField(string.Format(tagID.LogicPath, logic_name));
                            EditorGUILayout.LabelField("数据层: " + data_name);

                            EditorGUILayout.LabelField(string.Format(tagID.DataPath, data_name));
                            if (GUILayout.Button(Language_Editor.Str_Generate))
                            {
                                if (!string.IsNullOrEmpty(display.FieldName))
                                    StartGenerator();
                                else
                                    EditorUtility.DisplayDialog(
                                        Language_Editor.Str_Generate,
                                        Language_Editor.Str_Generate_Failed_Due2_Empty,
                                        Language_Editor.Str_Confirm);
                            }
                        }
                    }
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                Display display = _currDisplay[_selectIndex];
                EditorGUILayout.LabelField(display.FieldName);
            }

            if (GetBoolSessionState(Key_AutoGenerateConfig))
                if (GUILayout.Button(Language_Editor.Str_Refresh_Config))
                    RefreshGenerateConfig();
        }

        static Dictionary<AddType, List<Display>> _displayInfos = new Dictionary<AddType, List<Display>>();
        static Dictionary<string, int> _tmpRegistryIDs = new Dictionary<string, int>();
        static StringBuilder _stringBuilder = new StringBuilder();
        static void CollectTags()
        {
            _displayInfos.Clear();

            foreach (var tagID in _tagIDInfos)
            {
                _tmpRegistryIDs.Clear();
                var mTmpDisplay = new List<Display>();

                FieldInfo[] field_ids = tagID.Value.ID.GetFields(
                    BindingFlags.Public | BindingFlags.Static);

                foreach (FieldInfo field in field_ids)
                {
                    if (!field.IsLiteral) continue;

                    var v = field.GetValue(null);
                    var name = field.Name;
                    if (null != v && !string.IsNullOrEmpty(name))
                    {
                        if (_tmpRegistryIDs.ContainsKey(name))
                        {
                            Log.Err("Same keys!" + name);
                        }
                        else
                        {
                            _tmpRegistryIDs.Add(name, (int)v);
                        }
                    }
                }

                FieldInfo[] filed_names = tagID.Value.Name.GetFields(
                    BindingFlags.Public | BindingFlags.Static);

                foreach (FieldInfo field in filed_names)
                {
                    if (!field.IsLiteral) continue;

                    var v = field.GetValue(null);
                    if (null != v)
                    {
                        string tmp = v.ToString();
                        string field_name = field.Name;
                        int id;
                        if (_tmpRegistryIDs.TryGetValue(field_name, out id))
                        {
                            var display = new Display() { Name = tmp, FieldName = field_name, Id = id.ToString() };
                            mTmpDisplay.Add(display);
                        }
                    }
                }
                _displayInfos.Add(tagID.Key, mTmpDisplay);
                _tmpRegistryIDs.Clear();
            }
        }

        void StartGenerator()
        {
            TagID tagID = _tagIDInfos[_addType];
            Display display = _currDisplay[_selectIndex];
            string prefix = tagID.Prefix;
            string field_name = display.FieldName;
            string logic_name = string.Format(prefix + field_name);
            string data_name = string.Format("Data" + prefix + field_name);
            string logic_path = string.Format(tagID.LogicPath, logic_name);
            string data_path = string.Format(tagID.DataPath, data_name);
            if (FileOperation.FileExists(logic_path))
            {
                DisplayDialog_FileExists(logic_path);
                return;
            }
            if (FileOperation.FileExists(data_path))
            {
                DisplayDialog_FileExists(data_path);
                return;
            }
            _stringBuilder.Clear();
            switch (_addType)
            {
                case AddType.Behaviour:
                    bool isTween = string.Equals(_behaviourBaseType[_behaviourBaseTypeSelect], STR_BEHAVIOUR_BASE_TWEEN);
                    GeneratorNewTypeTemplate.GenerateBehaviour(_stringBuilder, logic_name, data_name, isTween, logic_path);
                    GeneratorNewTypeTemplate.GenerateDataBehaviour(_stringBuilder, data_name, logic_name, field_name, data_path);
                    break;
                case AddType.Component:
                    GeneratorNewTypeTemplate.GenerateComponent(_stringBuilder, logic_name, data_name, logic_path);
                    GeneratorNewTypeTemplate.GenerateDataComponent(_stringBuilder, data_name, logic_name, field_name, data_path);
                    break;
                case AddType.Member:
                    // GeneratorNewTypeTemplate.GenerateMember(mStringBuilder, logic_name, data_name, logic_path);
                    // GeneratorNewTypeTemplate.GenerateDataMember(mStringBuilder, data_name, logic_name, field_name, data_path);
                    break;
                default:
                    break;
            }
            _stringBuilder.Clear();

            SetSessionState(Key_AutoGenerateConfig, true);

            AssetDatabase.ImportAsset(logic_path);
            AssetDatabase.ImportAsset(data_path);
            AssetDatabase.Refresh();
        }

        void DisplayDialog_FileExists(string path)
        {
            string tip = string.Format("{0}\n{1}", path, Language_Editor.Str_Exists);
            EditorUtility.DisplayDialog(Language_Editor.Str_Generate, tip, Language_Editor.Str_Confirm);
            Log.Err(tip);
        }

        private static void RefreshGenerateConfig()
        {
            if (GetBoolSessionState(Key_AutoGenerateConfig))
            {
                SetSessionState(Key_AutoGenerateConfig, false);
                GeneratorUnionConfig.UIDynamicEffectConfigFileGenerator();
            }
        }

        const string Key_AutoGenerateConfig = "NewType_AutoGenerateConfig";
        static void SetSessionState(string key, bool value)
        {
            SessionState.SetBool(key, value);
        }

        static bool GetBoolSessionState(string key)
        {
            return SessionState.GetBool(Key_AutoGenerateConfig, false);
        }

        private static readonly Dictionary<AddType, TagID> _tagIDInfos = new Dictionary<AddType, TagID>()
        {
            [AddType.Behaviour] = new TagID()
            {
                Name = typeof(LanguageAttributeTag._Behaviour),
                ID = typeof(RegistryId._Behaviour),
                Prefix = "Behaviour",
                LogicPath = ConstEditor.Path.PATH_BEHAVIOUR,
                DataPath = ConstEditor.Path.PATH_DATA_BEHAVIOUR
            },
            [AddType.Component] = new TagID()
            {
                Name = typeof(LanguageAttributeTag._Component),
                ID = typeof(RegistryId._Component),
                Prefix = "Component",
                LogicPath = ConstEditor.Path.PATH_COMPONENT,
                DataPath = ConstEditor.Path.PATH_DATA_COMPONENT
            },
            [AddType.Member] = new TagID()
            {
                Name = typeof(LanguageAttributeTag._Member),
                ID = typeof(RegistryId._Member),
                Prefix = "Member",
                LogicPath = ConstEditor.Path.PATH_MEMBER,
                DataPath = ConstEditor.Path.PATH_DATA_MEMBER
            },
        };
    }
}