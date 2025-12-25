using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

using Random = UnityEngine.Random;

public class FruitManager : MonoBehaviour
{
    [Header("Element")]
    [SerializeField] private Fruit[] fruitPrefabs;
    [SerializeField] private Fruit[] spawnableFruits;             //Hiện Object trong Inspector 
    [SerializeField] private Transform fruitsParent;
    [SerializeField] private LineRenderer fruitDropLine;    

    private Fruit currentFruit;
  
    [Header("Setting")]                                     //Hiện biến trong Inspector (biến này có thể sửa từ Inspector mặc dù là private)
    [SerializeField] private float fruitSpawnPositionY;
    [SerializeField] private float spawndelay;
    private bool canSpawnNextFriut= true;
    private bool isControlling;

    [Header("Next Fruit Setting")]
     private int nextFruitIndex;

    [Header("Debug")]
    [SerializeField] private bool enableGizmos;

    [Header("Actions")]
    public static Action onNextFruitSet;

    private void Awake()
    {
        MergeManager.onMergeProcess += MergeProcessCallback;
    }

    // Start is called before the first frame update
    void Start()
    {

        SetNextFruitIndex();
        HideDropLine();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.instance.IsGameState()) // Nếu đang ở menu thì không chơi được
            return;

        if(canSpawnNextFriut)
            ManagePlayerInput();
    }

    private void ManagePlayerInput()                   //Đây là hàm quản lý thao tác điều khiển đầu vào
    {
        if (Input.GetMouseButtonDown(0))
            MouseDownCallBack();

        else if (Input.GetMouseButton(0))
        {
            if (isControlling)
                MouseDragCallBack();
            else
            {
                MouseDownCallBack();
            }
        }
        else if (Input.GetMouseButtonUp(0) && isControlling)
            MouseUpCallBack();
    }

    private void SpawnFruit()       // Đây là hàm sinh quả
    {
        Vector2 spawnPosition = GetSpawnPosition();                       //Đặt vị trí sinh quả tại nơi Click(x;y)
        spawnPosition.y = fruitSpawnPositionY;                                 //Cố định vị trí y của điểm sinh

        Fruit newFruit = spawnableFruits[nextFruitIndex];

        currentFruit = Instantiate(                             // <Sinh ra> 
                                    newFruit,                   //GameObject này
                                    spawnPosition,              //tại vị trí này
                                    Quaternion.identity,        //góc xoay: không
                                    fruitsParent);              // là con của của Object này
        SetNextFruitIndex();
        //currentFruit.name = "Fruit_" + Random.Range(0, 1000);
    }
    //----------------------------------------------------------------------------------------------------//
    private void SetNextFruitIndex()
    {
        nextFruitIndex = Random.Range(0, spawnableFruits.Length);
        onNextFruitSet?.Invoke();
    }

    public string GetNextFruitName()
    {
        return spawnableFruits[nextFruitIndex].name;
    }

    public Sprite GetNextFruitImage()
    {
        return spawnableFruits[nextFruitIndex].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite;
    }
    //---------Phần này là phần lấy vị trí click---------
    private Vector2 GetClickWorldPosition()                                    //Dùng vector lưu vị trí tọa độ click
    {
        return Camera.main.ScreenToWorldPoint(Input.mousePosition); 
    }

    private Vector2 GetSpawnPosition()
    {
        Vector2 clickedWorldPosition = GetClickWorldPosition();
        clickedWorldPosition.y = fruitSpawnPositionY;
        return clickedWorldPosition;

    }
   //--------Phần này là các thao tác điều khiển-------------
    private void MouseDownCallBack()            //Nút chuột trái (0) được nhấn
    {
        ShowDropLine();

        PlaceLineAtClickedPosition();

        SpawnFruit();
        isControlling = true;
    }
    private void MouseDragCallBack()            //Nút chuột trái được giữ
    {
        PlaceLineAtClickedPosition();
      //currentFruit.transform.position = new Vector2(GetSpawnPosition().x,fruitSpawnPositionY);
        currentFruit.Moving(new Vector2(GetSpawnPosition().x, fruitSpawnPositionY));    //Tạo hiệu ứng quả di chuyển theo tay
    }
    private void MouseUpCallBack()              //Nút chuột trái được thả
    {
        HideDropLine();
        currentFruit.EnablePhysics();
        canSpawnNextFriut = false;
        StartControlTimer();
        isControlling = false;
    }
    //------------Tạo thời gian nghỉ giữa các lần sinh quả----------
    private void StartControlTimer()   //Hàm dừng thời gian
    {
        Invoke("StopControlTimer", spawndelay);     // Gọi hàm trong ngoặc sau 1s
    }

    private void StopControlTimer()     // Dừng delay
    {
        canSpawnNextFriut = true;
    }

    //--------------Listener nhận xử lý merge fruit---------------------------------//
    private void MergeProcessCallback(FruitType fruitType, Vector2 spawnPosition)
    {
        for(int i = 0; i < fruitPrefabs.Length; i++)             //Duyệt nhanh tập hợp các prefabs mà không cần dùng map
        {
            if (fruitPrefabs[i].GetFruitType() == fruitType)      // nếu đúng loại quả được truyền vào fruitType (trước đó fruitType đã được truyền từ MergedFruit trong mergeman)
            {
                SpawnMergedFruit(fruitPrefabs[i], spawnPosition); // gọi hàm hợp nhất quả
                break;
            }
        }
    }

    private void SpawnMergedFruit(Fruit fruit, Vector2 spawnPosition)       //Hàm này dùng để sinh ra quả được hợp nhất
    {
       Fruit newFruit =  Instantiate(fruit, spawnPosition, Quaternion.identity,fruitsParent);
        newFruit.EnablePhysics();
    }

    //------------Tạo đường kẻ hướng rơi của quả------------
    private void PlaceLineAtClickedPosition()   //Vẽ đường kẻ tại vị trí
    {
        fruitDropLine.SetPosition(0, GetSpawnPosition());
        fruitDropLine.SetPosition(1, GetSpawnPosition() + Vector2.down * 15);
    }
    private void HideDropLine()     //Ẩn đường kẻ
    {
        fruitDropLine.enabled = false;
    }
   
    private void ShowDropLine()     //Hiện đường kẻ
    {
        fruitDropLine.enabled = true;
    }
    private void OnDestroy()
    {
        // Hủy đăng ký static event để tránh Memory Leak / lỗi khi Domain Reloading Off
        MergeManager.onMergeProcess -= MergeProcessCallback;
    }

#if UNITY_EDITOR    //Điều kiện tiền xử lý: Chỉ compile đoạn này trong Unity
    private void OnDrawGizmos()                                                 //Vẽ đường sinh quả bằng Gizmos
    {
        if (!enableGizmos)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(-50, fruitSpawnPositionY, 0), new Vector3(50, fruitSpawnPositionY, 0));
    }
#endif
}
