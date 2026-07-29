using UnityEngine;

public class PivotController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    { // ƒƒCƒ“ƒJƒƒ‰‚ğPivot‚Ìq‹Ÿ‚Éİ’è
        Camera.main.transform.parent = transform;
    }
}