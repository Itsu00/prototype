using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target_;//対象
    [SerializeField] private float speed = 3.0f;//進む速さ
    [SerializeField] private float attackRange = 1.5f;//攻撃範囲
    [SerializeField] private float coolDown = 2.5f;//クールダウン
    [SerializeField] private float separationRadius = 2.2f; // Scale 2.2 なら少し広め
    [SerializeField] private float separationWeight = 1.5f;

    private Node root;//ビヘイビアツリーの根
    private float attackTimer;
    private CharacterController controller;
    private static readonly List<Enemy> activeEnemies = new List<Enemy>();

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        controller = GetComponent<CharacterController>();

        var selector = new Selector();//var 型を自動で決める変数宣言

        //攻撃範囲内なら攻撃
        var attack = new Sequence();
        attack.AddChildren(new ConditionNode(IsInAttackRange));
        attack.AddChildren(new ActionNode(Attack));

        //それ以外なら追跡
        selector.AddChildren(attack);
        selector.AddChildren(new ActionNode(Chase));

        root = selector;
    }

    //フレームごとに1回呼び出される
    void Update()
    {
        root.Tick();
    }

    public void SetTarget(Transform target)
    {
        target_ = target;
    }

    private bool IsInAttackRange()
    {
        return Vector3.Distance(transform.position, target_.position) <= attackRange;
    }

    private NodeResult Attack()
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= coolDown)//クールダウンを超えたら攻撃
        {
            attackTimer = 0;
            Debug.Log("攻撃");//後でプレイヤーにダメージ処理
        }
        return NodeResult.SUCCESS;
    }

    private NodeResult Chase()
    {
        //Vector3 dir = target_.position - transform.position;//ベクトル
        //dir.y = 0;
        ////ほぼ重なっているときは向きを変えない
        //if (dir.sqrMagnitude < 0.0001f) return NodeResult.RUNNING;
        //dir.Normalize();
        //transform.rotation = Quaternion.LookRotation(dir);//回転
        ////transform.position += dir * speed_ * Time.deltaTime;
        //controller.Move(dir * speed * Time.deltaTime);//移動
        //return NodeResult.RUNNING;

        if (target_ == null) return NodeResult.FAILURE; // 保険もあると安心
        Vector3 toTarget = target_.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude < 0.0001f) return NodeResult.RUNNING;

        Vector3 moveDir = toTarget.normalized + ComputeSeparation();
        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        transform.rotation = Quaternion.LookRotation(toTarget.normalized);
        controller.Move(moveDir * speed * Time.deltaTime);

        return NodeResult.RUNNING;
    }

    void OnEnable()
    {
        activeEnemies.Add(this);
    }

    void OnDisable()
    {
        activeEnemies.Remove(this);
    }

    private Vector3 ComputeSeparation()
    {
        Vector3 push = Vector3.zero;
        int count = 0;

        for (int i = 0; i < activeEnemies.Count; i++)
        {
            Enemy other = activeEnemies[i];
            if (other == null || other == this) continue;

            Vector3 diff = transform.position - other.transform.position;
            float dy = Mathf.Abs(diff.y);
            diff.y = 0f;
            float dist = diff.magnitude;

            // 上下に重なっている（乗っかっている）ときは横に強く逃がす
            float effectiveRadius = dy < 2.0f ? separationRadius * 1.35f : separationRadius;

            if (dist < effectiveRadius)
            {
                if (dist < 0.001f)
                {
                    // 完全同座標の保険
                    float angle = (i * 137.5f) * Mathf.Deg2Rad;
                    diff = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    dist = 0.001f;
                }
                push += diff.normalized * ((effectiveRadius - dist) / effectiveRadius);
                count++;
            }
        }

        if (count == 0) return Vector3.zero;
        return (push / count) * separationWeight;
    }
}
