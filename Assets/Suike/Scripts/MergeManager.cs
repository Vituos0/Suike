using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class MergeManager : MonoBehaviour
{
    [Header("Actions")]
    public static Action<FruitType, Vector2> onMergeProcess;

    Fruit lastSender;
    // Start is called before the first frame update
    void Start()
    {
        Fruit.onCollisionWithfruit += CollisionBetweenFruitsCallBack; // đăng ký nhận làm xử lý sự kiện va chạm +=
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CollisionBetweenFruitsCallBack(Fruit sender, Fruit otherFruit)   //thực hiện xử lý sự kiện va chạm
    {
        if (lastSender != null) return;
        lastSender = sender;            // tránh va chạm kép, va chạm lặp lại nhiều lần trong mỗi khung hình

        ProcessMerge(sender, otherFruit);

        Debug.Log("Collision by: " + sender.name);
    }
    
    private void ProcessMerge(Fruit sender, Fruit otherFruit)  // phương thức xử lý: Xóa 2 object va chạm và sinh ra 1 object mới tại vị trí vừa phá hủy
    {
        FruitType mergeFruitType = sender.GetFruitType();
        mergeFruitType += 1;

        Vector2 newFruitpos = (sender.transform.position + otherFruit.transform.position) / 2;

        Destroy(sender.gameObject);
        Destroy(otherFruit.gameObject);

        StartCoroutine(ResetLastSenderCoroutine());
        onMergeProcess?.Invoke(mergeFruitType, newFruitpos);
    }

    IEnumerator ResetLastSenderCoroutine()
    {
        yield return new WaitForEndOfFrame();
        lastSender = null;
    }
    private void OnDestroy()
    {
        // Hủy đăng ký static event để tránh Memory Leak / lỗi khi Domain Reloading Off
        Fruit.onCollisionWithfruit -= CollisionBetweenFruitsCallBack;
    }
}
