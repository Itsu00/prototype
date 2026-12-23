using UnityEngine;

[RequireComponent(typeof(CharacterController))]//このスクリプトを付けるオブジェクトには、CharacterControllerが必ず必要という注意書き
public class Gravity : MonoBehaviour
{
    [SerializeField] private float gravity = -20.0f;//重力
    [SerializeField] private float slideSpeed = 3.0f;//他のキャラから滑り落ちる速さ
    private float verticalVelocity;//垂直速度
    private Vector3 slide;//滑り落ちる方向
    private CharacterController controller;

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    //フレームごとに1回呼び出される
    void Update()
    {
        //今地面に立っているか && 下向きに動いているか                          落下速度
        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = (float)-2.0;

        verticalVelocity += gravity * Time.deltaTime;

        //重力と滑り落ちを、まとめて1回のMoveで動かす
        Vector3 velocity = Vector3.up * verticalVelocity + slide;
        controller.Move(velocity * Time.deltaTime);
        slide = Vector3.zero;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        //相手の上に乗っていないなら何もしない(0.5以上で上向きの面)
        if (hit.normal.y < 0.5f) return;

        //相手がキャラ(CharacterController)でも敵(Enemy)でもなければ何もしない(地面や坂は除く)
        if (hit.collider.GetComponent<CharacterController>() == null
            && hit.collider.GetComponent<Enemy>() == null) return;

        //相手から離れる向き(水平方向のみ)
        Vector3 away = transform.position - hit.collider.transform.position;
        away.y = 0;

        //真上に乗って、ほぼ同じ位置のときは、向いている方向へ逃がす
        if (away.sqrMagnitude < 0.0001f) away = transform.forward;

        slide = away.normalized * slideSpeed;
    }
}
