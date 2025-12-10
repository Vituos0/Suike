using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Fruit : MonoBehaviour
{
    [Header("Data")]
    [SerializeField]private FruitType fruitType;

    [Header("Actions")]
    public static Action<Fruit, Fruit> onCollisionWithfruit;   // Đây chính là thông báo cho sự kiện: có va chạm với Fruit

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
        if(collision.collider.TryGetComponent(out Fruit otherFruit))        //kiểm tra xem có va chạm với Object Fruit nào khác không, nếu có thì đặt nó là otherFruit
        {

            if (otherFruit.GetFruitType() != fruitType) 
                return ;
                
            onCollisionWithfruit?.Invoke(this, otherFruit);   // .? là toán tử kiểm tra delegate phía trước có null hay không? nếu có tất cả đối tượng phía sau sẽ null
        }                                                      // nếu không null thì sẽ gọi delegate áp lên this ( object chứa và đang gọi method chứa this) và Oject other fruit
    }
    public FruitType GetFruitType()
    {
        return fruitType;
    }
}
