using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class PannalManager
{
    public enum Layer
    {
        Pannal,
        Tip
    }
    static Dictionary<Layer, Transform> layers = new Dictionary<Layer, Transform>();
    static Dictionary<string, BasePannal> pannals = new Dictionary<string, BasePannal>();
    static Transform root;
    static Transform canvas;
    static bool isInit = false;
    public static void Init()
    {
        if (isInit)
            return;
        isInit = true;
        root = GameObject.Find("Root").transform;
        canvas = GameObject.Find("Canvas").transform;
        layers.Add(Layer.Pannal, canvas.Find("Pannal"));
        layers.Add(Layer.Tip, canvas.Find("Tip"));
    }
    public static void Open<T>() where T : BasePannal
    {
        string name = typeof(T).ToString();
        if (pannals.ContainsKey(name))
        {
            return;
        }
        BasePannal panel = root.gameObject.AddComponent<T>();
       // pannals.Add(name, panel); // 加入字典管理
        panel.OnInit();
        panel.Init();

        Transform layer = layers[panel.layer];
        panel.skin.transform.SetParent(layer,false);
        pannals.Add(name, panel);
        panel.OnShow();

    }
    public static void Close(string name)
    {
        if (!pannals.ContainsKey(name))
        {
            return;
        }

        BasePannal panel = pannals[name];
        panel.OnClose();
        pannals.Remove(name);
        GameObject.Destroy(panel.skin);
        GameObject.Destroy(panel);
    }
}
