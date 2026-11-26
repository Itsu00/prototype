using UnityEngine;

[RequireComponent(typeof(CharacterController))]//このスクリプトを付けるオブジェクトには、CharacterControllerが必ず必要という注意書き
public class Gravity : MonoBehaviour
{
    [SerializeField] private float gravity_ = -20.0f;//重力
    private float verticalVelocity_;//垂直速度
    private CharacterController controller_;

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        controller_ = GetComponent<CharacterController>();
    }

    //フレームごとに1回呼び出される
    void Update()
    {
            //今地面に立っているか && 下向きに動いているか                          落下速度
        if (controller_.isGrounded && verticalVelocity_ < 0) verticalVelocity_ = (float)-2.0;

        verticalVelocity_ += gravity_ * Time.deltaTime;
        controller_.Move(Vector3.up * verticalVelocity_ * Time.deltaTime);
    }
}
