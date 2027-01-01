using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

[RequireComponent(typeof(Rigidbody), typeof(NetworkTransform))]
public class ObjectController : NetworkBehaviour, IPunchable
{
    [SerializeField]
    private float deadHeight = -5.0f;       // 死亡するY座標の高さ

    private GameObject target;      // 自身を吹っ飛ばしてきたオブジェクト
    private Rigidbody rb;           // Riditbody

    public override void Spawned()
    { // コンポーネント取得
        rb = GetComponent<Rigidbody>();
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        var gameManager = FindObjectOfType<GameManager>();     // NetworkRunnerを検索
        if (gameManager == null) return;

        // オブジェクト破棄時処理を呼び出し
        gameManager.DespawnObject();

        base.Despawned(runner, hasState);
    }

    public override void FixedUpdateNetwork()
    {
        if(transform.position.y < deadHeight)
        { // 座標が一定の高さ以下になったら
            if (target != null)
            { // プレイヤーに飛ばされていれば
                float fLength = (-transform.position).magnitude;        // 長さ
                var scoreable = target.GetComponent<IScoreable>();
                if (scoreable != null)
                { // スコア加算が可能なら、加算
                    scoreable.AddScore(fLength);
                }
            }

            var runner = FindObjectOfType<NetworkRunner>();     // NetworkRunnerを検索
            if (runner == null) return;

            // NetworkRunnerを検索して、オブジェクトを破棄
            runner.Despawn(GetComponent<NetworkObject>());
        }
    }

    // 別のものとぶつかった時
    private void OnCollisionEnter(Collision collision)
    {
        GameObject gameObject = collision.gameObject;       // ゲームオブジェクト
        if(gameObject.tag == PlayerAvatar.tagName)
        { // もしプレイヤーだったなら        
            IPunchable punchable = gameObject.GetComponent<IPunchable>();
            if (punchable == null || target == null) return;

            // プレイヤーを吹っ飛ばす
            punchable.AddForce(collision.relativeVelocity, target);
        }
    }

    // 吹っ飛ばし力の加算処理
    public void AddForce(Vector3 force, GameObject gameObject)
    { // 吹っ飛ばし処理
        RpcAddForce(force);
        if(gameObject.tag == PlayerAvatar.tagName) target = gameObject;        // 吹っ飛ばしてきたプレイヤーを保存
    }

    // 吹っ飛ばしの内部処理
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RpcAddForce(Vector3 force)
    {
        rb.AddForce(force, ForceMode.Impulse);
    }
}
