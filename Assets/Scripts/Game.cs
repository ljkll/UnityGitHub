using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject candy;
    [SerializeField] GameObject eater;
    [SerializeField] float speed = 2f;
    bool win = false;
    // Update is called once per frame
    void Update()
    {
        CheckWin();
    }
    private void CheckWin()
    {
        if (win)
            return;
        if (Vector2.Distance(candy.transform.position, eater.transform.position) < 1.5f)
        {
            candy.transform.position = Vector2.MoveTowards(
                candy.transform.position,
                eater.transform.position,
                speed * Time.deltaTime);

            if (Vector2.Distance(candy.transform.position, eater.transform.position) < 1)
            {
                EatCindy();
            }
        }
    }
    void EatCindy()
    {
        win = true;
        candy.SetActive(false);
        Destroy(candy);
    }
}
