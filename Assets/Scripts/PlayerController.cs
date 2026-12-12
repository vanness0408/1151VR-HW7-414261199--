using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 角色：左右移動，接到金幣時通知導演
public class PlayerController : MonoBehaviour
{
    public GameDirector director;
    public float moveSpeed = 10f;
    public float limitX = 8.5f;

    void Update()
    {
        if (director.IsGameOver) return;

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x + ReadHorizontal() * moveSpeed * Time.deltaTime, -limitX, limitX);
        transform.position = p;
    }

    // 新舊 Input 系統都可以用
    float ReadHorizontal()
    {
        float h = 0f;
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.leftArrowKey.isPressed || k.aKey.isPressed) h -= 1f;
            if (k.rightArrowKey.isPressed || k.dKey.isPressed) h += 1f;
        }
#else
        h = Input.GetAxisRaw("Horizontal");
#endif
        return h;
    }

    // 接住觸發事件
    void OnTriggerEnter(Collider other)
    {
        CoinItem coin = other.GetComponent<CoinItem>();
        if (coin == null || director.IsGameOver) return;

        director.AddMoney(coin.value);
        Destroy(coin.gameObject);
    }
}
