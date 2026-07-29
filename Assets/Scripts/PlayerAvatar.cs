using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class PlayerAvatar : NetworkBehaviour
{
    [SerializeField] private GameObject head;      // カメラのついている頭
    public readonly string tagName = "Player";     // タグ名
    private NetworkCharacterController charactorController;     // キャラクターコントローラー
    private float maxspeed = 50.0f;     // 速度の係数
    private float jumpImpulse = 16.0f;  // ジャンプ力
    private PunchController punch;      // パンチアクション用
    private PlayerAvatarView view;      // プレイヤーカメラ管理オブジェクト

    public override void Spawned()
    { // キャラクターコントローラーを取得
        charactorController = GetComponent<NetworkCharacterController>();

        // パンチコンポーネントを取得
        punch = GetComponent<PunchController>();

        // パラメータを変更
        charactorController.maxSpeed = maxspeed;
        charactorController.jumpImpulse = jumpImpulse;

        if (Object.HasStateAuthority)
        { // 自分自身のアバターにカメラを追従させる
            view = head.GetComponent<PlayerAvatarView>();
            view.SetCameraTarget();
        }
    }

    public override void FixedUpdateNetwork()
    {
        // 移動
        var inputDirection = new Vector3(Input.GetAxis("Horizontal"),
            0.0f,
            Input.GetAxis("Vertical"));

        if (Object.HasStateAuthority)
        { // カメラが存在する場合
            Vector3 v2 = inputDirection.z * view.camHolder.transform.forward;
            Vector3 h2 = inputDirection.x * view.camHolder.transform.right;

            inputDirection = (v2 + h2).normalized;
        }

        charactorController.Move(inputDirection);

        // ジャンプ
        if(Input.GetKey(KeyCode.Space))
        {
            charactorController.Jump();
        }

        // パンチ
        if(Input.GetKey(KeyCode.Return))
        {
            punch.DoPunch();
        }
    }
}