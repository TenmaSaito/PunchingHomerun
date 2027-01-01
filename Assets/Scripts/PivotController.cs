using UnityEngine;

public class PivotController : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    { // ƒƒCƒ“ƒJƒƒ‰‚ğPivot‚Ìq‹Ÿ‚Éİ’è
        var mainCamera = GameObject.FindGameObjectWithTag("MainCamera");

        mainCamera.transform.SetParent(transform);
        mainCamera.transform.localPosition = Vector3.zero;
        mainCamera.transform.localRotation = Quaternion.identity;
    }
}