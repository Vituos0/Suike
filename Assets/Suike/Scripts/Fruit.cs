using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Fruit : MonoBehaviour
{
    [Header("Data")]
    [SerializeField]private FruitType fruitType;
    private bool isCollided;
    private bool canbeMerged;

    [Header("Actions")]
    public static Action<Fruit, Fruit> onCollisionWithfruit;   // Đây chính là thông báo cho sự kiện: có va chạm với Fruit

    [Header("Effects")]
    [SerializeField] private ParticleSystem mergeParticles;

    // Start is called before the first frame update
    void Start()
    {
        Invoke("AllowMerge", .25f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void AllowMerge()
    {
        canbeMerged = true;
    }
    public void Moving(Vector2 targetPosition)
    {
        transform.position = targetPosition;
    }
    public void EnablePhysics()
    {
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        GetComponent<Collider2D>().enabled = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ManageCollision(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ManageCollision(collision);
    }

    // Method này quản lý việc va chạm giữa 2 trái cây
    private void ManageCollision(Collision2D collision)
    {
        isCollided = true;  //chỉ là check xem có va chạm hay không
        
        if (!canbeMerged)   //nếu không merge đc, thoát hàm ngay
                return;

        if (collision.collider.TryGetComponent(out Fruit otherFruit))        //kiểm tra xem có va chạm với Object Fruit nào khác không, nếu có thì đặt nó là otherFruit
        {

            if (otherFruit.GetFruitType() != fruitType)
                return;

            if (!otherFruit.CanBeMerge())
                return;

            onCollisionWithfruit?.Invoke(this, otherFruit);   // .? là toán tử kiểm tra delegate phía trước có null hay không? nếu có tất cả đối tượng phía sau sẽ null
        }                                                      // nếu không null thì sẽ gọi delegate áp lên this ( object chứa và đang gọi method chứa this) và Oject other fruit
    }
    public FruitType GetFruitType()
    {
        return fruitType;
    }
    public bool hasCollided()
    {
        return isCollided;
    }
    public bool CanBeMerge()
    {
        return canbeMerged;
    }
    public void Merge()
    {
        if (mergeParticles != null)
        {
             mergeParticles.transform.SetParent(null);
             mergeParticles.Play();

        }

        Destroy(gameObject);
    }
}
