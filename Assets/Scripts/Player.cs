using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5.0f;//進む速度
    [SerializeField] private float rotateSpeed = 540.0f;//回転角度(度/秒)
    [SerializeField] private float sprintSpeed = 8.0f;//ダッシュ速度
    private CharacterController controller;//当たり判定 Capsule Colliderの代わり
    private bool isSprinting;//ダッシュ中か

    //スティックの入力値格納用変数
    private Vector2 moveInput;//入力操作
    private Transform camera_;//カメラ

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        camera_ = Camera.main.transform;//カメラ呼び出し
        controller = GetComponent<CharacterController>();
    }

    public void OnMove(InputValue value)//入力
    {
        moveInput = value.Get<Vector2>();//value.Get<Vector2>() 入力を(x,y)で保存
        Debug.Log("入力: " + moveInput);
    }

    public void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed;
    }

    //フレームごとに1回呼び出される
    void Update()
    {
        Move();
    }

    private void Move()//移動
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
        float currentSpeed = isSprinting ? sprintSpeed : speed;
        controller.Move(transform.forward * currentSpeed * Time.deltaTime);//speed_ * Time.deltaTime フレームレートに関係なく一定の速度で進む
    }
}
