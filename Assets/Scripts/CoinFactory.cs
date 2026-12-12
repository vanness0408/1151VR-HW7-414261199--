using UnityEngine;

// 產生器：每隔一段時間，在隨機位置產生金幣／銀幣／銅幣
public class CoinFactory : MonoBehaviour
{
    [Header("Prefabs")]
    public CoinItem goldPrefab;
    public CoinItem silverPrefab;
    public CoinItem bronzePrefab;

    [Header("Interval / Speed")]
    [Min(0.1f)] public float interval = 0.8f;   // 幾秒產生一個
    [Min(0.1f)] public float speed = 4f;        // 掉落速度

    [Header("Rate（出現權重）")]
    [Min(0f)] public float goldRate = 1f;
    [Min(0f)] public float silverRate = 3f;
    [Min(0f)] public float bronzeRate = 6f;

    [Header("隨機位置（由左至右）")]
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 11f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        CoinItem prefab = PickPrefab();
        if (prefab == null) return;

        Vector3 position = new Vector3(Random.Range(minX, maxX), spawnY, 0f);
        CoinItem coin = Instantiate(prefab, position, Quaternion.identity);
        coin.speed = speed;
    }

    CoinItem PickPrefab()
    {
        float total = goldRate + silverRate + bronzeRate;
        if (total <= 0f) return null;

        float r = Random.Range(0f, total);
        if (r < goldRate) return goldPrefab;
        if (r < goldRate + silverRate) return silverPrefab;
        return bronzePrefab;
    }
}
