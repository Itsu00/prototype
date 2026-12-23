using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab_;
    [SerializeField] private Transform target_;//追う対象
    [SerializeField] private Transform cameraTransform_;//視界基準にするカメラ

    [Header("湧き場所（坂の近くや左右のEmptyを登録）")]
    [SerializeField] private Transform[] spawnPoints_;   // 坂の入口・左右などの候補
    [SerializeField] private bool preferCameraView = true;
    [SerializeField] private float maxViewAngle = 55f;   // カメラ正面から±何度までを「視界内」とみなすか

    [Header("数・距離・間隔")]
    [SerializeField] private int minCount = 6;//1回に出す最小数
    [SerializeField] private int maxCount = 10;//1回に出す最大数
    [SerializeField] private float fallbackDistance = 12.0f; // 候補がない時のフォールバック距離
    [SerializeField] private float groupRadius = 1.0f;//塊の広がり
    [SerializeField] private float spawnYOffset = 0;    // 地面/坂にめり込まない高さ
    [SerializeField] private float interval = 20.0f;//出現間隔

    private float timer_;

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start() 
    {
        if (cameraTransform_ == null && Camera.main != null)
            cameraTransform_ = Camera.main.transform;

        SpawnGroup();
    }

    void Update()
    {
        timer_ += Time.deltaTime;
        if (timer_ < interval) return;

        timer_ = 0;
        SpawnGroup();
    }

    private void SpawnGroup()
    {
        if (enemyPrefab_ == null || target_ == null) return;

        int count = Random.Range(minCount, maxCount + 1);//最大値が含まれないため+1する
        Vector3 center = PickSpawnCenter();

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle * groupRadius;
            Vector3 position = center + new Vector3(offset.x, spawnYOffset, offset.y);

            //壁の中なら、近くの歩ける場所に直す(見つからなければ出さない)
            if (!NavMesh.SamplePosition(position, out NavMeshHit navHit, 5.0f, NavMesh.AllAreas)) continue;

            //壁(NavMeshの端)に近すぎる位置は出さない
            if (NavMesh.FindClosestEdge(navHit.position, out NavMeshHit edge, NavMesh.AllAreas) && edge.distance < 1.2f) continue;

            GameObject enemy = Instantiate(enemyPrefab_, navHit.position, Quaternion.identity);
            var enemyComp = enemy.GetComponent<Enemy>();
            if (enemyComp != null) enemyComp.SetTarget(target_);
        }
    }

    private Vector3 PickSpawnCenter()
    {
        // 1. 坂の近くなどの候補があれば、視界内のものを優先して選ぶ
        if (spawnPoints_ != null && spawnPoints_.Length > 0)
        {
            Transform chosen = null;

            if (preferCameraView && cameraTransform_ != null)
            {
                // 最大数回の抽選で視界内の候補を拾う（無ければ全体から選ぶ）
                for (int attempt = 0; attempt < 8; attempt++)
                {
                    Transform candidate = spawnPoints_[Random.Range(0, spawnPoints_.Length)];
                    if (candidate != null && IsInCameraCone(candidate.position))
                    {
                        chosen = candidate;
                        break;
                    }
                }
            }

            if (chosen == null)
            {
                chosen = spawnPoints_[Random.Range(0, spawnPoints_.Length)];
            }

            if (chosen != null)
            {
                return chosen.position;
            }
        }

        // 2. 候補未設定なら、カメラ前方の扇形（またはターゲット周辺）に湧かす
        if (preferCameraView && cameraTransform_ != null)
        {
            Vector3 camForward = cameraTransform_.forward;
            camForward.y = 0f;
            if (camForward.sqrMagnitude < 0.001f) camForward = Vector3.forward;
            camForward.Normalize();

            float yaw = Random.Range(-maxViewAngle, maxViewAngle);
            Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * camForward;
            return target_.position + dir * fallbackDistance;
        }

        Vector2 fallbackDir = Random.insideUnitCircle.normalized;
        return target_.position + new Vector3(fallbackDir.x, 0f, fallbackDir.y) * fallbackDistance;
    }

    private bool IsInCameraCone(Vector3 worldPos)
    {
        Vector3 toPos = worldPos - cameraTransform_.position;
        toPos.y = 0f;
        Vector3 camForward = cameraTransform_.forward;
        camForward.y = 0f;

        if (toPos.sqrMagnitude < 0.001f || camForward.sqrMagnitude < 0.001f) return true;

        float angle = Vector3.Angle(camForward.normalized, toPos.normalized);
        return angle <= maxViewAngle;
    }
}
