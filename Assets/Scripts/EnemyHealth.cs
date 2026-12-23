using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHp_ = 3;//敵の体力
    private int hp_;
    private Renderer rend;
    private Color baseColor;

    void Awake()
    {
        hp_ = maxHp_;
        rend = GetComponentInChildren<Renderer>();
        baseColor = rend.material.color;
    }

    public void TakeDamage(int damage)
    {
        hp_ -= damage;
        Debug.Log("敵に命中 残りHP: " + hp_);

        if (hp_ <= 0)
        {
            Destroy(gameObject);
            return;
        }

        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        rend.material.color = baseColor;
    }
}
