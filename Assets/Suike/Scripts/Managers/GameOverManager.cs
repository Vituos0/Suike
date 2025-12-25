using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    [Header("Element")]
    [SerializeField] private GameObject deadLine;
    [SerializeField] private Transform fruitsParent;

    [Header("Timer")]
    [SerializeField] private float durationThreshold;
    private float timer;
    private bool timerOn;
    private bool itOver;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   
        if(!itOver)
            ManageGameOver();

    }

    private void ManageGameOver()
    {
        if (timerOn)
        {
            ManageTimerOn();
        }
        else
            {
            if (IsFruitAboveLine())
                StartTimer();
            }
    }
    private void ManageTimerOn()
    {
        timer += Time.deltaTime;

        if (!IsFruitAboveLine())
            StopTimer();
        if (timer >= durationThreshold)
        {
            GameOver();
        }
    }
    private bool IsFruitAboveLine()
    {
        for (int i = 0; i < fruitsParent.childCount; i++)
        {
            Fruit fruit = fruitsParent.GetChild(i).GetComponent<Fruit>();   // đặt tên cho Component Script Fruit 
            if (!fruit.hasCollided())                                       // nếu quả chưa được settled (đã thả tay và va chạm) thì bỏ qua những dòng tiếp theo và chạy bước nhảy tiếp theo của vòng lặp
                continue;

            if (IsFruitAboveLine(fruitsParent.GetChild(i)))     // 
                return true;
        }
        return false;
    }
    
    private bool IsFruitAboveLine(Transform fruit) // Ở đây đã dùng nạp chồng toán tử, 2 hàm cùng tên nhưng khác tham số truyền vào -> 2 hàm khác nhau
    {
        if (fruit.position.y > deadLine.transform.position.y)
            return true;

        return false;
    }

    private void StartTimer()
    {
        timer = 0;
        timerOn = true;
    }
    
    private void StopTimer()
    {
        timerOn = false;
    }

    private void GameOver()
    {
        Debug.LogWarning("GameOver!");
        itOver = true;

        GameManager.instance.SetGameoverState();
    }
}
