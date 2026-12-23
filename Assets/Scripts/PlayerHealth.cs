using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 3;//体力(1にすると一撃死)
    [SerializeField] private float invincibleTime = 0.8f;//被弾後の無敵時間
    [SerializeField] private float restartDelay = 2.0f;//死亡してからやり直すまでの秒数
    [SerializeField] private Slider hpSlider;//HPゲージ(なくてもOK)

    private int hp;
    private bool isInvincible;
    private bool isDead;
    private Renderer rend;
    private Color baseColor;

    void Awake()
    {
        hp = maxHp;
        rend = GetComponentInChildren<Renderer>();
        baseColor = rend.material.color;
    }

    void Start()
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHp;
            hpSlider.value = hp;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible) return;

        hp -= damage;
        Debug.Log("Playerが被弾 残りHP: " + hp);
        if (hpSlider != null) hpSlider.value = hp;

        if (hp <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(Hurt());
    }

    //被弾:赤く光って、少しの間は無敵
    private IEnumerator Hurt()
    {
        isInvincible = true;
        rend.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        rend.material.color = baseColor;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Player死亡");
        rend.material.color = Color.black;

        //操作できなくする
        GetComponent<Player>().enabled = false;
        GetComponent<PlayerInput>().enabled = false;

        StartCoroutine(Restart());
    }

    private IEnumerator Restart()
    {
        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);//シーンをやり直す
    }
}
