using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed_ = 5.0f;//進む速度
    [SerializeField] private float rotateSpeed_ = 540.0f;//回転角度(度/秒)
    private CharacterController controller_;//当たり判定 Capsule Colliderの代わり

    //スティックの入力値格納用変数
    private Vector2 moveInput_;//入力操作
    private Transform cam_;//カメラ

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        cam_ = Camera.main.transform;//カメラ呼び出し
        controller_ = GetComponent<CharacterController>();
    }

    public void OnMove(InputValue value)//入力
    {
        moveInput_ = value.Get<Vector2>();//value.Get<Vector2>() 入力を(x,y)で保存
        Debug.Log("入力: " + moveInput_);
    }

    //フレームごとに1回呼び出される
    void Update()
    {
        Move();
    }

    private void Move()//移動
    {
        if (moveInput_ == Vector2.zero) return;

        Vector3 cameraForward = cam_.forward;//前方向
        Vector3 cameraRight = cam_.right;//右方向(斜め下)
        cameraForward.y = 0;//地面と平行
        cameraRight.y = 0;//地面と平行
        cameraForward.Normalize();//長さを1にする
        cameraRight.Normalize();//長さを1にする

        /// <summary>
        /// 移動
        /// </summary>
        //移動ベクトルを作成
        Vector3 moveDirection = (cameraForward * moveInput_.y + cameraRight * moveInput_.x).normalized;
                                //カメラの前方向 * 前後移動  + カメラの右方向 * 左右移動
        //入力方向を向く
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);//Quaternion : 回転を表す型
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed_ * Time.deltaTime);
                                                //回転A        から      Bへ           割合tだけ近づけた回転
        //向いた方向へ進む
        //transform.position += transform.forward * speed_ * Time.deltaTime;
        controller_.Move(transform.forward * speed_ * Time.deltaTime);//speed_ * Time.deltaTime フレームレートに関係なく一定の速度で進む
    }
}
