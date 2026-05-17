using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePannal : MonoBehaviour
{
    /// <summary> 加载路径 </summary>
    public string skinPath;

    /// <summary> 面板物体 </summary>
    public GameObject skin;
    public PannalManager.Layer layer = PannalManager.Layer.Pannal;
    public void Init()
    {
      
        skin = Instantiate(Resources.Load<GameObject>(skinPath));
        Debug.Log(skin.transform.position);
    }
    public virtual void OnInit()
    {
        //skin = Instantiate(Resources.Load<GameObject>(skinPath));
    }
    public virtual void OnShow()
    {
       
    }
    public virtual void OnClose()
    {
        
    }
    public void Close()
    {
        string name = GetType().ToString();
        PannalManager.Close(name);
    }
}
