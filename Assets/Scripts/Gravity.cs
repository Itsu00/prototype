using UnityEngine;

[RequireComponent(typeof(CharacterController))]//このスクリプトを付けるオブジェクトには、CharacterControllerが必ず必要という注意書き
public class Gravity : MonoBehaviour
{
    [SerializeField] private float gravity = -20.0f;//重力
    private float verticalVelocity;//垂直速度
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
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }
}
