using System;
using System.Collections;
using UnityEngine;

public class WeaponSwing : MonoBehaviour
{
    [SerializeField] private Transform pivot;//振る軸(WeaponPivot)
    [SerializeField] private float restAngle = -30.0f;//構えている角度
    [SerializeField] private float swingAngle = 80.0f;//振り下ろした角度
    [SerializeField] private float swingTime = 0.1f;//振り下ろす時間
    [SerializeField] private float returnTime = 0.1f;//構えに戻る時間

    public bool IsSwinging { get; private set; }//振っている最中か

    void Start()
    {
        pivot.localRotation = Quaternion.Euler(restAngle, 0, 0);
    }

    //振る。振り下ろしきった瞬間に onHit が呼ばれる
    public void Swing(Action onHit)
    {
        if (IsSwinging) return;
        StartCoroutine(SwingRoutine(onHit));
    }

    private IEnumerator SwingRoutine(Action onHit)
    {
        IsSwinging = true;
        yield return Rotate(restAngle, swingAngle, swingTime);//振り下ろす
        onHit?.Invoke();//ここで判定
        yield return Rotate(swingAngle, restAngle, returnTime);//構えに戻る
        IsSwinging = false;
    }

    private IEnumerator Rotate(float from, float to, float time)
    {
        float t = 0;
        while (t < time)
        {
            t += Time.deltaTime;
            pivot.localRotation = Quaternion.Euler(Mathf.Lerp(from, to, t / time), 0, 0);
            yield return null;
        }
        pivot.localRotation = Quaternion.Euler(to, 0, 0);
    }
}
