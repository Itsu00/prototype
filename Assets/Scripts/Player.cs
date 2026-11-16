using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed_ = 5.0f;//歩く速度
    [SerializeField] private float rotateSpeed_ = 540.0f;//回転角度(度/秒)
    [SerializeField] private float moveAngle_ = 10.0f;//角度差以内になったら前進

    //スティックの入力値格納用変数
    private Vector2 moveInput;
    private Transform camera;

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        camera = Camera.main.transform;
    }

    public void OnMove(InputValue value)//入力
    {
        moveInput = value.Get<Vector2>();
        Debug.Log("入力: " + moveInput);
    }

    //フレームごとに1回呼び出される
    void Update()
    {
        Move();
    }

    private void Move()
    {
        if (moveInput == Vector2.zero) return;

        Vector3 cameraForward = camera.forward;
        Vector3 cameraRight = camera.right;
        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();

        //移動
        //移動ベクトルを作成
        Vector3 moveDirection = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;

        //入力方向を向く
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed_ * Time.deltaTime);

        //向いた方向へ進む
        transform.position += transform.forward * speed_ * Time.deltaTime;
    }
}
