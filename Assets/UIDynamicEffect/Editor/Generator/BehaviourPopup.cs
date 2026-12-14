// 此文件由工具生成.


using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
	public static class BehaviourPopup
	{
		public static readonly string[] PopupName = new string[]
		{
			"显隐",
			"透明度",
			"颜色",
			"成员播放",
			"位置",
			"缩放",
			"初始化文本",
			"打字机",
		};
		public static DataBehaviour GetDataBehaviour(int Index)
		{
			switch (Index)
			{
				case 0: return Pool.Instance.Get<DataBehaviourActive>();
				case 1: return Pool.Instance.Get<DataBehaviourAlpha>();
				case 2: return Pool.Instance.Get<DataBehaviourColor>();
				case 3: return Pool.Instance.Get<DataBehaviourPlayMember>();
				case 4: return Pool.Instance.Get<DataBehaviourPosition>();
				case 5: return Pool.Instance.Get<DataBehaviourScale>();
				case 6: return Pool.Instance.Get<DataBehaviourTextInit>();
				case 7: return Pool.Instance.Get<DataBehaviourTextWriter>();
			}
			return null;
		}
		public static string GetDataBehaviourDesc(System.Type t)
		{
			switch (t.Name)
			{
				case "DataBehaviourActive": return PopupName[0];
				case "DataBehaviourAlpha": return PopupName[1];
				case "DataBehaviourColor": return PopupName[2];
				case "DataBehaviourPlayMember": return PopupName[3];
				case "DataBehaviourPosition": return PopupName[4];
				case "DataBehaviourScale": return PopupName[5];
				case "DataBehaviourTextInit": return PopupName[6];
				case "DataBehaviourTextWriter": return PopupName[7];
			}
			return "Unknown";
		}
	}
}

