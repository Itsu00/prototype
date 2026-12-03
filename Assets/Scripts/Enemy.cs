using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target_;//対象
    [SerializeField] private float speed = 3.0f;//進む速さ
    [SerializeField] private float attackRange = 1.5f;//攻撃範囲
    [SerializeField] private float coolDown = 2.5f;//クールダウン
    
    private Node root;//ビヘイビアツリーの根
    private float attackTimer;
    private CharacterController controller;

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
        Vector3 dir = target_.position - transform.position;//ベクトル
        dir.y = 0;

        //ほぼ重なっているときは向きを変えない
        if (dir.sqrMagnitude < 0.0001f) return NodeResult.RUNNING;

        dir.Normalize();

        transform.rotation = Quaternion.LookRotation(dir);//回転
        //transform.position += dir * speed_ * Time.deltaTime;
        controller.Move(dir * speed * Time.deltaTime);//移動
        return NodeResult.RUNNING;
    }
}
