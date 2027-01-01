using UnityEngine;
using Fusion;
using TMPro;

public class PlayerAvatar : NetworkBehaviour, IPunchable, IScoreable
{
    [SerializeField] 
    private GameObject head;      // カメラのついている頭

    [SerializeField]
    private float deadHeight = -5.0f;       // 落ちた判定の基準Y座標

    [SerializeField]
    private float forceIncrease = 1.0f;     // 吹っ飛ばし力の増加係数

    [SerializeField]
    private int waitNextScene = 250;        // 次のシーンに移るまでの待機時間

    static public readonly string tagName = "Player";     // タグ名
    private NetworkCharacterController charactorController;     // キャラクターコントローラー
    private PunchController punchController;      // パンチアクション用
    private PlayerAvatarView view;      // プレイヤーカメラ管理オブジェクト
    private GameObject target;          // 自身を吹っ飛ばしてきたオブジェクト
    public float moveSpeed = 3.0f;      // プレイヤーの移動速度
    private float punchForce = 0.0f;    // 吹っ飛ばし力
    public float score { get; private set; } = 0f;           // スコア
    private bool isKeyUp = false;       // 直前にキーを離したか
    private bool isDead = false;        // 既に死んでいるか
    private TextMeshProUGUI scoreUI;    // スコア用UI
    private TextMeshProUGUI powerUI;    // パワー用UI

    public override void Spawned()
    { // キャラクターコントローラーを取得
        charactorController = GetComponent<NetworkCharacterController>();

        // パンチコンポーネントを取得
        punchController = GetComponent<PunchController>();

        if (Object.HasStateAuthority)
        { // 自分自身のアバターにカメラを追従させる
            view = head.GetComponent<PlayerAvatarView>();
            view.SetCameraTarget();
        }

        // スコアUIを取得
        scoreUI = GameObject.FindGameObjectWithTag("Score").GetComponent<TextMeshProUGUI>();

        // パワーUIを取得
        powerUI = GameObject.FindGameObjectWithTag("Power").GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        // パンチ関連
        if (Input.GetKey(KeyCode.Return))
        { // パンチボタン長押しで、吹っ飛ばし力加算
            punchForce += forceIncrease;

            // 吹っ飛ばし力を表示
            Debug.Log(punchForce);
        }
        else if (Input.GetKeyUp(KeyCode.Return))
        { // パンチボタンを離して、吹っ飛ばし発動
            isKeyUp = true;
        }

        if(isDead)
        { // 死んでいた場合
            var mainCamera = GameObject.FindGameObjectWithTag("MainCamera");        // メインカメラ
            if (mainCamera == null)
            { // 検索失敗
                Debug.Log("mainCamera is null");
                return;
            }

            // メインカメラの親を外す
            mainCamera.transform.SetParent(null);

            var launcher = FindAnyObjectByType<GameLauncher>();     // ランチャー
            if (launcher == null)
            { // 検索失敗
                Debug.Log("launcher is null");
                return;
            }

            // サーバーから切断
            launcher.Shutdown();
        }

        if (scoreUI != null)
        { // 総合吹っ飛ばし距離を表示
            scoreUI.SetText("総合吹っ飛ばし距離 : {0:2}m", score);
        }

        if (powerUI != null)
        { // 総合吹っ飛ばし距離を表示
            powerUI.SetText("吹っ飛ばしパワー : {0:2}N", punchForce);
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

        // 移動量を適用
        charactorController.Move(inputDirection);

        // ジャンプ
        if(Input.GetKey(KeyCode.Space))
        {
            charactorController.Jump();
        }

        if(isKeyUp)
        { // Fusion2の更新時、既にキーを離していたら、パンチ発動！ + 変数リセット
            punchController.SetForce(punchForce);
            punchController.DoPunch();
            punchForce = 0.0f;
            isKeyUp = false;
        }

        if(transform.position.y <= deadHeight)
        { // 死亡判定時
            transform.position = new Vector3(0.0f, 50.0f, 0.0f);
        }
    }

    // 吹っ飛ばし力の加算処理
    public void AddForce(Vector3 force, GameObject gameObject)
    { // 吹っ飛ばし処理
        charactorController.Velocity += force;
        target = gameObject;        // 自身を吹っ飛ばしてきたオブジェクトを保存
    }

    public void AddScore(float value)
    { // 値を加算
        score += value * 1.5f;
    }
}