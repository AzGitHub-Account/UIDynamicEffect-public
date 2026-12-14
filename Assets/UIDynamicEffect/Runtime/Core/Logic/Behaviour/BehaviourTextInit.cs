using UnityEngine;
using TMPro;


namespace UIDynamicEffect.Runtime
{
	public class BehaviourTextInit : InstantBehaviour<DataBehaviourTextInit>
	{
		private TMP_Text _text;
		protected override bool _isValidTarget => _text != null;

		protected override void OnParseTyped(Transform transform, DataBehaviourTextInit data)
		{
			_text = transform.GetComponent<TMP_Text>();
		}

		protected override void OnEnter()
		{
			_text.text = Data.Text;
#if UNITY_EDITOR
			_text.SetAllDirty();
#endif
		}

		protected override void OnRelease() => _text = null;
	}
}

