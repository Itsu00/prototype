using UnityEngine;

public class FollowCamera: MonoBehaviour
{
    public Transform target_;//追いかける対象
    public Vector3 offset_ = new Vector3(0, 10, -7);//対象からの相対位置
    public float smooth_ = 5.0f;//追従のなめらかさ

    //MonoBehaviourが作成された後、Updateが最初に実行される前に一度だけ呼び出される
    void Start()
    {
        transform.rotation = Quaternion.Euler(55, 0, 0);
    }

    //フレームごとに1回呼び出される
    void LateUpdate()
    {
        Vector3 goal = target_.position + offset_;//カメラの行きたい位置
        transform.position = Vector3.Lerp(transform.position, goal, smooth_ * Time.deltaTime);//線形補間 なめらかに移動
        //transform.LookAt(target.position);//常に対象の方を向く
    }
}
