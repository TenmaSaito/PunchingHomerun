using UnityEngine;
using Fusion;

public class PunchController : NetworkBehaviour
{
    private float rayLength = 100.0f;       // レイの長さ
    private float punchForce = 0.0f;        // 吹っ飛ばし力

    [SerializeField]
    private float upperForce = 10.0f;       // 上昇する高さ

    [SerializeField]
    private float maxPunchForce = 1000.0f;  //最大の吹っ飛ばし力

    public override void FixedUpdateNetwork()
    { // レイ表示
        Debug.DrawRay(transform.position, transform.forward * rayLength);
    }

    /// <summary>
    /// 吹っ飛ばし力の設定処理
    /// </summary>
    /// <param name="fForce"> 吹っ飛ばす力 </param>
    public void SetForce(float fForce)
    {
        punchForce = fForce;
        if(punchForce >= maxPunchForce)
        { // 吹っ飛ばし力が最大値以上になった場合、修正
            punchForce = maxPunchForce;
        }
    }

    /// <summary>
    /// 向いている方向に敵が存在し、一定距離に近づいている場合敵を吹っ飛ばします
    /// </summary>
    public void DoPunch()
    {
        Ray ray = new Ray(transform.position, transform.forward);       // 飛ばすレイ
        RaycastHit hitInfo;     // 当たった対象

        // レイを正面に飛ばす
        if(Physics.Raycast(ray, out hitInfo))
        { // 当たった場合
            GameObject target = hitInfo.collider.gameObject;        // 当たった対象
            IPunchable punchable;
            punchable = target.GetComponent<IPunchable>();
            if (punchable == null)
            { // パンチコントローラを持っていない場合、親から探す
                punchable = target.GetComponentInParent<IPunchable>();
                if (punchable == null)
                { // 持っていない場合、コントローラがない為スキップ
                    Debug.Log("Not Have IPunchable");
                    return;
                }
            }

            Vector3 force;                  // 飛ばす力

            // 飛ばす向きと力を計算
            force = ray.direction * punchForce;
            force.y = upperForce;

            // パンチを送る
            punchable.AddForce(force, gameObject);

            Debug.Log("DoPunch! force: " + force);
        }
        else
        {
            Debug.Log("Didn't Hit");
        }

        // 吹っ飛ばし力をリセット
        punchForce = 0.0f;
    }
}