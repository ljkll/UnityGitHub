using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelPannal : BasePannal
{
    private Transform levelSelect;
    private Transform level;
    private TextMeshProUGUI starCount;
    private Button backButton;
    public override void OnInit()
    {
        skinPath = "LevelPanel";
        layer = PannalManager.Layer.Pannal;
    }
    public override void OnShow()
    {
        //
        level = skin.transform.Find("Level");
        levelSelect = skin.transform.Find("LevelSelect");
      //  level = levelSelect.transform.Find("Level");
        starCount = skin.transform.Find("StarCount").GetComponent<TextMeshProUGUI>();
        backButton = skin.transform.Find("BackButton").GetComponent<Button>();
        backButton.onClick.AddListener(OnBackClick);
        GenerateLevel();

    }
    private void OnBackClick()
    {
        SceneManager.LoadScene(0);
        Close();
    }
    private void GenerateLevel()
    {
        for (int i = 0; i < 25; i++)
        {
            GameObject go = Instantiate(level.gameObject, levelSelect);
            go.name = (i + 1).ToString();
            Button button = go.GetComponent<Button>();
            button.onClick.AddListener(() =>
            {
                Close();
                SceneManager.LoadScene("Level" + go.name);
            });

            TextMeshProUGUI text = go.transform.Find("Text").GetComponent<TextMeshProUGUI>();
            text.text = (i + 1).ToString();

            go.SetActive(true);
        }
    }
}
