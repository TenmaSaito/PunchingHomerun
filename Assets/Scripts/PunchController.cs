using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Fusion.Analyzer;

public class PunchController : NetworkBehaviour
{
    private PlayerAvatar playerAvatar;      // アバター
    private Rigidbody rigidbody;            // Rigidbody
    private Vector3 currentForce;           // 殴られた力
    private bool isComplete;                // 殴られ終わったか
    private float rayLength = 100.0f;       // レイの長さ
    public float punchForce = 1.0f;         // 吹っ飛ばし力

    public override void Spawned()
    { // プレイヤーアバターとRigidbodyを取得し変数をクリア
        playerAvatar = GetComponent<PlayerAvatar>();
        rigidbody = GetComponent<Rigidbody>();
        currentForce = Vector3.zero;
        isComplete = true;
    }

    public override void FixedUpdateNetwork()
    { // レイ表示
        Debug.DrawRay(transform.position, transform.forward * rayLength);

        if(isComplete == false)
        { // 加速度を適用
            GetComponent<CharacterController>().SimpleMove(currentForce.normalized * currentForce.magnitude);
            isComplete = true;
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
            PunchController punchController;
            if (target.tag != playerAvatar.tagName )
            { // プレイヤーのタグではなかった場合スキップ
                punchController = target.GetComponentInParent<PunchController>();
                if (punchController == null)
                {
                    Debug.Log("UnPlayer");
                    return;
                }
            }
            else
            {
                punchController = target.GetComponent<PunchController>();
            }

            Vector3 force;                  // 飛ばす力

            // 飛ばす向きと力を計算
            force = ray.direction * punchForce;
            force.y = 0.1f * punchForce;

            // パンチを送る
            punchController.RpcSetPunched(force);

            Debug.Log("DoPunch! force: " + force);
        }
        else
        {
            Debug.Log("Didn't Hit");
        }
    }

    /// <summary>
    /// パンチを受けた際に、加速度を保存してフラグを立てます
    /// </summary>
    [Rpc(RpcSources.Proxies, RpcTargets.StateAuthority)]
    void RpcSetPunched(Vector3 force)
    {
        currentForce = force;
        isComplete = false;
    }
}
