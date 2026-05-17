using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainPannal : BasePannal
{
    Button startBtn;
    public override void OnInit()
    {
        skinPath = "MainPannal";
        layer = PannalManager.Layer.Pannal;
        DontDestroyOnLoad(gameObject);
    }

    public override void OnShow()
    {
        startBtn = skin.transform.Find("StartBtn").GetComponent<Button>();
        startBtn.onClick.AddListener(OnStartClick);
    }

    public override void OnClose()
    {
       
    }
    void OnStartClick()
    {
        SceneManager.LoadScene(1);
        Close();
    }
}
