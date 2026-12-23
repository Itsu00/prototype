using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHp_ = 3;//敵の体力
    private int hp_;

    void Awake()
    {
        hp_ = maxHp_;
    }

    public void TakeDamage(int damage)
    {
        hp_ -= damage;
        Debug.Log("敵に命中 残りHP: " + hp_);
        if (hp_ <= 0) Destroy(gameObject);//倒れたら消える
    }
}
