using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab_;
    [SerializeField] private Transform target_;//追う対象
    [SerializeField] private int minCount = 6;//1回に出す最小数
    [SerializeField] private int maxCount = 10;//1回に出す最大数
    [SerializeField] private float spawnDistance = 20.0f;//追う対象からの距離
    [SerializeField] private float groupRadius = 4.0f;//塊の広がり
    [SerializeField] private float interval = 20.0f;//出現間隔

    private float timer_;

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start() 
    {
        SpawnGroup();
    }

    void Updata()
    {
        timer_ += Time.deltaTime;
        if (timer_ < interval) return;

        timer_ = 0;
        SpawnGroup();
    }

    private void SpawnGroup()
    {
        int count = Random.Range(minCount, maxCount + 1);//最大値が含まれないため+1する

        //追う対象の周りのランダムな位置
        Vector2 direction = Random.insideUnitCircle.normalized;
        Vector3 center = target_.position + new Vector3(direction.x, 0, direction.y) * spawnDistance;

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle * groupRadius;
            Vector3 position = center + new Vector3(offset.x, 1.5f, offset.y);

            GameObject enemy = Instantiate(enemyPrefab_, position, Quaternion.identity);
            enemy.GetComponent<Enemy>().SetTarget(target_);
        }
    }
}
