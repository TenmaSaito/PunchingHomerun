using UnityEngine;

public class PlayerAvatarView : MonoBehaviour
{
    [SerializeField] private GameObject camHolderPrefab;    // camHolder Prefab
    [SerializeField] private GameObject pivotPrefab;        // pivot Prefab
    public GameObject camHolder { private set; get; }       // camHolder
   
    public void SetCameraTarget()
    { // カメラホルダーを作成
        camHolder = Instantiate(camHolderPrefab);

        // カメラホルダーのマネージャを取得
        var manager = camHolder.GetComponent<CameraManager>();
        manager.target = gameObject.transform.parent;
        manager.lookAngle = 0;
        manager.tiltAngle = 0;
    }

    void OnDestroy()
    { // プレイヤー死亡時、カメラホルダーも破棄
        Destroy(camHolder);
    }
}
