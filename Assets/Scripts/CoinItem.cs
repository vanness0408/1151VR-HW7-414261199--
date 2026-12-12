using UnityEngine;

// 掉落物：往下掉、掉出畫面自動 Destroy
public class CoinItem : MonoBehaviour
{
    public int value = 10;          // 金額
    public float speed = 4f;        // 掉落速度（由 Factory 指定）
    public float spinSpeed = 120f;  // 旋轉速度

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

        Camera cam = Camera.main;
        if (cam != null && cam.WorldToViewportPoint(transform.position).y < -0.05f)
        {
            Destroy(gameObject);
        }
    }
}
