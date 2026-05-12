using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMgr : MonoBehaviour
{
    private static UIMgr _instance;
    public static UIMgr Instance => _instance;
    private Transform _canvas;
    // 存储面板引用
    private Dictionary<string, BasePanel> _panelDic = new ();
    // 下一次按esc，是打开esc面板还是关闭
    public bool isEscOpen = true;

    private void Awake()
    {
        _canvas = GetComponent<Transform>();
        if (_instance is not null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            _instance = this;   
        }
    }

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        ShowPanel<BeginPanel>();   
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SceneManager.GetActiveScene().name.Equals("GameScene") && !_panelDic.ContainsKey("SettingPanel")
                && !_panelDic.ContainsKey("VictoryPanel") && !_panelDic.ContainsKey("LosePanel"))
            {
                if (isEscOpen)
                {
                    ShowPanel<EscPanel>(false);
                    isEscOpen = false;
                }
                else
                {
                    HidePanel("EscPanel");
                    isEscOpen = true;
                }   
            }
        }
    }
    
    // 显示面板
    public T ShowPanel<T>(bool isOpenFade = true) where T : BasePanel
    {
        var panelName = typeof(T).Name;
        if (_panelDic.ContainsKey(panelName))
        {
            _panelDic[panelName].ShowMe();
        }
        else
        {
            var obj = GameObject.Instantiate(Resources.Load<GameObject>("Panels/" + panelName));
            if (obj != null)
            {
                obj.transform.SetParent(_canvas,false);
                var component = obj.GetComponent<T>();
                if (component != null)
                {
                    if (!isOpenFade)
                    {
                        component.isOpenFade = false;
                    }
                    _panelDic.Add(panelName, component);
                    component.ShowMe();
                }
            }
            
        }

        return _panelDic[panelName] as T;
    }
    // 隐藏面板
    public void HidePanel(string panelName)
    {
        if (_panelDic.ContainsKey(panelName))
        {
            _panelDic[panelName].HideMe(() =>
            {
                Destroy(_panelDic[panelName].gameObject);
                _panelDic.Remove(panelName);
            });
        }
    }
    // 清除所有面板
    public void HideAllPanels()
    {
        foreach (var kv in _panelDic)
        {
            _panelDic[kv.Key].HideMe(() =>
            {
                Destroy(kv.Value.gameObject);
            });
        }
        _panelDic.Clear();
    }
}
