using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5.0f;//進む速度
    [SerializeField] private float rotateSpeed = 540.0f;//回転角度(度/秒)

    [SerializeField] private float sprintSpeed = 8.0f;//ダッシュ速度
    [SerializeField] private float maxStamina = 100.0f;//スタミナの最大値
    [SerializeField] private float staminaDrain = 25.0f;//1秒間で減るスタミナの量
    [SerializeField] private float staminaRecover = 15.0f;//1秒間で回復する量
    [SerializeField] private float recoverDelay = 1.0f;//走るのをやめてから回復し始めるまでの時間
    [SerializeField] private float resumeStamina = 20.0f;//息切れ後、ダッシュを再開できる時間
    [SerializeField] private Slider staminaSlider;//体力ゲージ(UI)

    [SerializeField] private Transform weaponPivot;//武器の支点(振る軸)
    [SerializeField] private int attackDamage = 1;//攻撃力
    [SerializeField] private float attackReach = 1.5f;//攻撃の当たる位置(前方)
    [SerializeField] private float attackRadius = 1.2f;//攻撃の当たる広さ
    [SerializeField] private float swingTime = 0.15f;//振り下ろす時間
    [SerializeField] private float attackCooldown = 0.4f;//次に攻撃できるまでの時間
    [SerializeField] private float restAngle = -30.0f;//構えている角度
    [SerializeField] private float swingAngle = 80.0f;//振り下ろした角度

    private CharacterController controller;//当たり判定 Capsule Colliderの代わり
    private InputAction sprintAction;//ダッシュ入力
    private float stamina;//スタミナ
    private float recoverTimer;//回復までの待ち時間
    private bool isExhausted;//息切れ中か

    private bool isAttacking;//攻撃中か

    //スティックの入力値格納用変数
    private Vector2 moveInput;//入力操作
    private Transform camera_;//カメラ

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        camera_ = Camera.main.transform;//カメラ呼び出し
        controller = GetComponent<CharacterController>();
        sprintAction = GetComponent<PlayerInput>().actions["Sprint"];

        stamina = maxStamina;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = stamina;

        weaponPivot.localRotation = Quaternion.Euler(restAngle, 0, 0);//構えの姿勢にする
    }

    public void OnMove(InputValue value)//入力
    {
        moveInput = value.Get<Vector2>();//value.Get<Vector2>() 入力を(x,y)で保存
        Debug.Log("入力: " + moveInput);
    }

    public void OnAttack(InputValue value)
    {
        if (!value.isPressed || isAttacking) return;//押した瞬間だけ、攻撃中は無視
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        isAttacking = true;

        //振り下ろす
        float t = 0;
        while (t < swingTime)
        {
            t += Time.deltaTime;
            float angle = Mathf.Lerp(restAngle, swingAngle, t / swingTime);
            weaponPivot.localRotation = Quaternion.Euler(angle, 0, 0);
            yield return null;
        }

        Hit();//振り下ろした瞬間に判定

        //構えに戻す
        weaponPivot.localRotation = Quaternion.Euler(restAngle, 0, 0);

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    private void Hit()
    {
        Vector3 center = transform.position + transform.forward * attackReach;
        Collider[] hits = Physics.OverlapSphere(center, attackRadius);

        foreach (Collider hit in hits)
        {
            EnemyHealth health = hit.GetComponent<EnemyHealth>();
            if (health != null) health.TakeDamage(attackDamage);
        }
    }

    //フレームごとに1回呼び出される
    void Update()
    {
                            //ダッシュしたい      &&       動いている          && 息切れしてない
        bool sprinting = sprintAction.IsPressed() && moveInput != Vector2.zero && !isExhausted;

        UpdateStamina(sprinting);
        Move(sprinting);
    }

    private void UpdateStamina(bool sprinting)
    {
        if (sprinting)
        {
            stamina -= staminaDrain * Time.deltaTime;
            recoverTimer = recoverDelay;//走っている間は回復待ちをリセット

            if (stamina <= 0)
            {
                stamina = 0;
                isExhausted = true;//息切れ
            }
        }
        else
        {
            if (recoverTimer > 0)
            {
                recoverTimer -= Time.deltaTime;//回復までの待ち時間
            }
            else
            {
                stamina = Mathf.Min(stamina + staminaRecover * Time.deltaTime, maxStamina);
            }

            if (isExhausted && stamina >= resumeStamina) isExhausted = false;//回復したら再開OK
        }

        staminaSlider.value = stamina;//ゲージに反映
    }

    private void Move(bool sprinting)//移動
    {
        if (moveInput == Vector2.zero) return;

        Vector3 cameraForward = camera_.forward;//前方向
        Vector3 cameraRight = camera_.right;//右方向(斜め下)
        cameraForward.y = 0;//地面と平行
        cameraRight.y = 0;//地面と平行
        cameraForward.Normalize();//長さを1にする
        cameraRight.Normalize();//長さを1にする

        /// <summary>
        /// 移動
        /// </summary>
        //移動ベクトルを作成
        Vector3 moveDirection = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;
                                //カメラの前方向 * 前後移動  + カメラの右方向 * 左右移動
        //入力方向を向く
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);//Quaternion : 回転を表す型
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        //回転A        から      Bへ           割合tだけ近づけた回転
        //向いた方向へ進む
        //transform.position += transform.forward * speed_ * Time.deltaTime;
        float currentSpeed = sprinting ? sprintSpeed : speed;//押している間だけダッシュ
        controller.Move(transform.forward * currentSpeed * Time.deltaTime);//speed_ * Time.deltaTime フレームレートに関係なく一定の速度で進む
    }
}
