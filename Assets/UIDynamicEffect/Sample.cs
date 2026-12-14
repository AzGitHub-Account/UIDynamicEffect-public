using UnityEngine;
using UIDynamicEffect.Runtime;
using TMPro;

public class Sample : MonoBehaviour
{
    [SerializeField]
    private GameObject _ui;
    [HideInInspector]
    public GameObject UI
    {
        get { return _ui; }
        set
        {
            _name.text = value != null ? value.name : "-";
            if (value != _ui)
            {
                _ui = value;
            }
        }
    }

    [SerializeField]
    private int Id = Const.INVALID_RUNTIME_ID;
    [SerializeField]
    private TMP_InputField _inputField;
    [SerializeField]
    private TMP_Text _name;
    [SerializeField]
    private string _memberName = string.Empty;
    [SerializeField]
    private bool _isHide = false;
    [SerializeField]
    private GameObject _root;
    [SerializeField]
    private TMP_Text _hideText;

    [SerializeField]
    private UpdateDrive _updateDrive;

    private void OnEnable()
    {
        if (null == _updateDrive)
        {
            _updateDrive = transform.GetComponent<UpdateDrive>();
            if (null == _updateDrive)
            {
                _updateDrive = gameObject.AddComponent<UpdateDrive>();
            }
        }

        UI = _ui;
    }

    private void OnDisable()
    {
    }

    public void OnHideClicked()
    {
        _isHide = !_isHide;
        _root.SetActive(!_isHide);
        _hideText.text = _isHide ? ">" : "<";
    }

    public void OnLoadClicked()
    {
        Id = Manager.Instance.LoadAsync(_ui);
        _inputField.text = "AddScripts";
    }

    public void OnPlayClicked()
    {
        _memberName = _inputField.text;
        Manager.Instance.Play(Id, _memberName);
        OnHideClicked();
    }

    public void OnPauseClicked()
    {
        Manager.Instance.Pause(Id, _memberName);
    }

    public void OnResumeClicked()
    {
        Manager.Instance.Resume(Id, _memberName);
    }

    public void OnStopClicked()
    {
        Manager.Instance.Stop(Id, _memberName);
    }

    public void OnUnloadClicked()
    {
        Manager.Instance.Unload(Id);
    }

    public void OnLogClicked()
    {
        Manager.Instance.LogAllInfo();
        Pool.Instance.LogPool();
        // CurveManager.Instance.LogCurveInfo();
        // FindTool.LogFindInfo();
        ConfigCache.Instance.LogAllInfo();
    }


    private float _timer;
    private int _frameCount;
    private float _fps;
    private GUIStyle _style;

    void Awake()
    {
        _style = new GUIStyle();
        _style.fontSize = 26;
        _style.normal.textColor = Color.green;
    }

    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        _timer += Time.unscaledDeltaTime;
        _frameCount++;

        if (_timer >= 0.5f)
        {
            _fps = _frameCount / _timer;
            _timer = 0f;
            _frameCount = 0;
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(50, 50, 300, 50), "FPS: " + _fps.ToString("F1"), _style);
    }
}