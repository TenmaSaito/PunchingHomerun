using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // インスペクタからPrefab化したCanvasを居れる用の変数
    public GameObject fade;

    GameObject fadeCanvas;      // 操作するCanvas

    // Start is called before the first frame update
    void Start()
    {
        // FadeManager.csのisFadeInstanceを参照する
        if(!FadeManager.isFadeInstance)
        {
            Instantiate(fade);
        }

        // 起動時にCanvasの生成をちょっと待つ
        Invoke("findFadeObject", 0.02f);
    }

    // Update is called once per frame
    void Update()
    {
    }

    void findFadeObject()
    {
        fadeCanvas = GameObject.FindGameObjectWithTag("Fade");      // canvasを見つける

        // フラグを立てる
        fadeCanvas.GetComponent<FadeManager>().fadeIn();
    }

    public void NextScene()
    {
        // 現在のシーン番号に1足した番号を持っておく
        int nSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // 最大シーン番号と比較して超えそうになったら0に戻す
        if (nSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            nSceneIndex = 0;
        }

        sceneChange(nSceneIndex);
    }

    public async void sceneChange(int sceneIndex)
    { // シーン変更の非同期処理
        // フラグを立てる
        fadeCanvas.GetComponent<FadeManager>().fadeOut();
        
        await Task.Delay(200);                  // 暗転するまで待つ

        SceneManager.LoadScene(sceneIndex);     // シーン変更
    }
}
