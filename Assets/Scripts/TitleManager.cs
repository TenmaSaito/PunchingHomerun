using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleManager : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.Return))
        {
            var sceneControlller = FindAnyObjectByType<SceneController>();
            if(sceneControlller == null)
            {
                Debug.Log("sceneControlller is null");
                return;
            }

            // Ÿ‚ÌƒV[ƒ“‚Ö‘JˆÚ
            sceneControlller.NextScene();
        }
    }
}
