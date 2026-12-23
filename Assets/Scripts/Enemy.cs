using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target_;//対象
    [SerializeField] private float speed = 3.0f;//進む速さ
    [SerializeField] private float attackRange = 1.5f;//攻撃範囲
    [SerializeField] private float coolDown = 2.5f;//クールダウン

    private Node root;//ビヘイビアツリーの根
    private float attackTimer;

    private WeaponSwing weaponSwing;//棒を振る係

    private NavMeshAgent agent;//経路を探して歩く係

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;

        var selector = new Selector();//var 型を自動で決める変数宣言

        //攻撃範囲内なら攻撃
        var attack = new Sequence();
        attack.AddChildren(new ConditionNode(IsInAttackRange));
        attack.AddChildren(new ActionNode(Attack));

        //それ以外なら追跡
        selector.AddChildren(attack);
        selector.AddChildren(new ActionNode(Chase));

        root = selector;

        weaponSwing = GetComponent<WeaponSwing>();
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
        agent.isStopped = true;

        Debug.Log("Attack呼ばれた");//確認用

        //攻撃中もPlayerの方を向く
        Vector3 dir = target_.position - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(dir);

        attackTimer += Time.deltaTime;
        if (attackTimer >= coolDown && !weaponSwing.IsSwinging)//クールダウンを超えたら振る
        {
            attackTimer = 0;
            weaponSwing.Swing(DealDamage);
        }
        return NodeResult.SUCCESS;
    }

    private void DealDamage()
    {
        //振り下ろした瞬間にまだ範囲内ならダメージ
        if (!IsInAttackRange()) return;

        PlayerHealth health = target_.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(1);
    }

    private NodeResult Chase()
    {
        if (target_ == null) return NodeResult.FAILURE;

        agent.isStopped = false;
        agent.SetDestination(target_.position);//最短ルートを自動で探して進む
        return NodeResult.RUNNING;
    }
}
