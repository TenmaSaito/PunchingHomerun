using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;

public class GameLauncher : MonoBehaviour, INetworkRunnerCallbacks
{
    [SerializeField]
    private NetworkRunner networkRunnerPrefab;      // ネットワークランナー

    [SerializeField]
    private NetworkPrefabRef playerAvatarPrefab;    // 生成するプレイヤーアバター

    [SerializeField]
    private NetworkPrefabRef gameManagerAvatarPrefab;    // 生成するゲームマネージャ

    [SerializeField]
    private int waitNextScene = 250;        // 次のシーンに移るまでの待機時間

    private bool isShutdown = false;        // シャットダウンが呼ばれたか
    public bool isMasterClient { get; private set; } = false;       // 自分がマスタークライアントか
    public int[] playerId { get; private set; }                     // 各プレイヤーのネットワークID
    public int maxPlayer { get; private set; } = 1;                 // 最大接続可能人数

    // Start is called before the first frame update
    private async void Start()
    { // NetworkRunnerを作成！
        var networkRunner = Instantiate(networkRunnerPrefab);

        // GameLauncherをNetworkRunnerのコールバック対象に追加
        networkRunner.AddCallbacks(this);

        // 共有モードのセッションに参加 (非同期)
        var result = await networkRunner.StartGame(new StartGameArgs 
        { 
            GameMode = GameMode.Shared,
            PlayerCount = maxPlayer
        });

        // 結果を表示
        Debug.Log(result);
    }

    // Update is called once per frame
    void Update()
    {
        if (isShutdown == false) return;

        waitNextScene--;        // 遷移待機時間を減らす
        if (waitNextScene <= 0)
        { // シーンを遷移
            var sceneController = FindAnyObjectByType<SceneController>();     // シーン操作
            if (sceneController == null)
            { // 検索失敗
                Debug.Log("sceneController is null");
                return;
            }

            // シーンを遷移
            sceneController.NextScene();

            // 自分自身を破棄
            Destroy(gameObject);
        }
    }

    // 接続切断処理
    public async void Shutdown()
    {
        var runner = FindAnyObjectByType<NetworkRunner>();
        if (runner == null) return;

        await runner.Shutdown();
        isShutdown = true;
    }

    void INetworkRunnerCallbacks.OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        // セッションへ参加したプレイヤーが自分自身かどうかを判定する
        if (player == runner.LocalPlayer)
        { // アバターの初期位置を計算する（半径30の円の内部のランダムな点）
            Vector3 rand = UnityEngine.Random.insideUnitCircle * 30f;
            Vector3 spawnPosition = new Vector3(rand.x, 5f, rand.y);

            // 自分自身のアバターをスポーンする
            var playerObject = runner.Spawn(playerAvatarPrefab, spawnPosition, Quaternion.identity);
            runner.SetPlayerObject(player, playerObject);

            // 自分自身が、始めてサーバに入ったマスタークライアントかどうかを確認
            if (runner.IsSharedModeMasterClient == true)
            { // ゲームマネージャーを生成
                runner.Spawn(gameManagerAvatarPrefab);
                isMasterClient = true;
            }
        }

        // プレイヤーのIDを保存
        playerId.SetValue(player.AsIndex, playerId.Length);
    }

    void INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    void INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    void INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    void INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    void INetworkRunnerCallbacks.OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    void INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    void INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    void INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    void INetworkRunnerCallbacks.OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }
    void INetworkRunnerCallbacks.OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    void INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }
}
