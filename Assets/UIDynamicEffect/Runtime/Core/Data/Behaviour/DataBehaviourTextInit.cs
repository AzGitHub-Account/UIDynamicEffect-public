using MessagePack;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
	[MessagePackObject]
#if UNITY_EDITOR
	[MessagePackId(RegistryId._Behaviour.TextInit, typeof(DataBehaviour))]
	[MessagePackBindLogic(typeof(BehaviourTextInit), typeof(Behaviour))]
	[BehaviourPopup(LanguageAttributeTag._Behaviour.TextInit)]
#endif
	[System.Serializable]
	public partial class DataBehaviourTextInit : DataBehaviour
	{
		[Key(100)] public string Text = string.Empty;

		protected override void OnRecycle()
		{
			Text = string.Empty;
		}
	}
}

