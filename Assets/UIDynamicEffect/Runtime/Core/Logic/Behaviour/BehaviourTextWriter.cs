using UnityEngine;
using TMPro;


namespace UIDynamicEffect.Runtime
{
	public class BehaviourTextWriter : TweenBehaviour<DataBehaviourTextWriter>
	{
		private TMP_Text _tmpText;
		private int _maxLength;

		protected override void OnParseTyped(Transform transform, DataBehaviourTextWriter data)
		{
			_tmpText = transform.GetComponent<TMP_Text>();
		}

		protected override void OnEnter()
		{
			_tmpText.text = Data.Label;
			_maxLength = _tmpText.GetParsedText().Length;
			base.OnEnter();
		}

		protected override void OnProgress(float normalized)
		{
			int count = LerpUtils.LerpCeil2Int(0, _maxLength, normalized);
			if (_tmpText.maxVisibleCharacters == count) { return; }
			_tmpText.maxVisibleCharacters = count;
#if UNITY_EDITOR
			// 编辑器中只修改 text 不会触发重绘，需要主动调用
			_tmpText.ForceMeshUpdate();
#endif
		}

		protected override void OnRelease()
		{
			_tmpText = null;
			_maxLength = 0;
		}
	}
}

