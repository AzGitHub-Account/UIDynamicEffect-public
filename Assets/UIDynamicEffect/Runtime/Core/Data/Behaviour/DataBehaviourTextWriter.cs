using MessagePack;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
	[MessagePackObject]
#if UNITY_EDITOR
	[MessagePackId(RegistryId._Behaviour.TextWriter, typeof(DataBehaviour))]
	[MessagePackBindLogic(typeof(BehaviourTextWriter), typeof(Behaviour))]
	[BehaviourPopup(LanguageAttributeTag._Behaviour.TextWriter)]
#endif
	[System.Serializable]
	public partial class DataBehaviourTextWriter : DataBehaviour
	{
		[Key(100)] public string Label = string.Empty;

		protected override void OnRecycle()
		{
			Label = string.Empty;
		}
	}
}

