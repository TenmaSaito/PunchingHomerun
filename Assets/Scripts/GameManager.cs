using UnityEngine;
using TMPro;
using Fusion;

public class GameManager : NetworkBehaviour
{
    [Networked, HideInInspector]
    public int objectNum { get; set; } = 0;      // 現在のオブジェクト数

    [SerializeField]
    private int maxObjectNum = 50;      // オブジェクトの最大数

    [SerializeField]
    private NetworkPrefabRef objectAvatarPrefab;    // 生成するオブジェクト

    [Networked]
    public bool isStarted { get; private set; } = false;    // ゲームの開始フラグ

    [Networked]
    public float timer { get; private set; } = 30.0f;     // 制限時間

    [Networked]
    public int winnerIdx { get; private set; } = -1;     // 勝者のインデックス

    private TextMeshProUGUI timerUI;         // タイマーUI
    private TextMeshProUGUI resultUI;        // リザルトUI
    GameLauncher gameLauncher;               // ゲームランチャー

    public override void Spawned()
    { // オブジェクトの総数をリセット + タイマーUI取得
        gameLauncher = FindAnyObjectByType<GameLauncher>();
        if (gameLauncher.isMasterClient)
        { // マスタークライアントなら、変数を初期化
            isStarted = false;
            objectNum = 0;
            winnerIdx = -1;
        }

        timerUI = GameObject.FindGameObjectWithTag("Timer").GetComponent<TextMeshProUGUI>();
        resultUI = GameObject.FindGameObjectWithTag("Result").GetComponent<TextMeshProUGUI>();
    }

    public override void FixedUpdateNetwork()
    {
        if(Random.Range(0, 60) == 0 && objectNum < maxObjectNum && timer > 0.0f)
        {
            var runner = FindObjectOfType<NetworkRunner>();     // NetworkRunnerを検索
            if (runner == null) return;

            // オブジェクトの初期位置を計算する（半径30の円の内部のランダムな点）
            Vector3 rand = UnityEngine.Random.insideUnitCircle * 30f;
            Vector3 spawnPosition = new Vector3(rand.x, 30.0f, rand.y);

            // オブジェクトを生成
            runner.Spawn(objectAvatarPrefab, spawnPosition, Quaternion.identity);
            objectNum++;    // オブジェクト数を加算
        }

        if (gameLauncher.isMasterClient && timer > 0.0f)
        { // マスタークライアントなら
            timer -= Runner.DeltaTime;      // 経過時間分制限時間を減らす
        }

        // 制限時間表示
        timerUI.SetText("制限時間 : {0:2}秒", timer);
        if (timer <= 0.0f)
        { // 制限時間が過ぎたとき
            var player = FindAnyObjectByType<PlayerAvatar>();

            // 勝者を表示
            resultUI.enabled = true;
            resultUI.SetText("結果 : 吹っ飛ばした距離は...\n{0:2}m!\nEnterでタイトル", player.score);

            if (Input.GetKey(KeyCode.Return))
            {
                var sceneControlller = FindAnyObjectByType<SceneController>();
                if (sceneControlller == null)
                {
                    Debug.Log("sceneControlller is null");
                    return;
                }

                // 次のシーンへ遷移
                sceneControlller.NextScene();
            }
        }
    }

    // オブジェクトの総数減少処理
    public void DespawnObject()
    {
        objectNum--;        // 総数を減少
    }
}
