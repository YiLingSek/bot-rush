using TMPro;
using UnityEngine;

public class FloatingDamageTextItem : MonoBehaviour
{
    [SerializeField] Canvas canvas;
    [SerializeField] TextMeshProUGUI damageText;
    [SerializeField] float floatSpeed = 1f;
    [SerializeField] float curveWidth = 0.5f; // how wide the rainbow arc is
    [SerializeField] float lifetime = 1.5f;

    Vector3 startPos;
    float timeAlive = 0f;
    void Start()
    {
        //if (canvas) canvas.worldCamera = Camera.main;
    }
    public void Setup(float damage)
    {
        damageText.text = "-"+damage.ToString();
        startPos = transform.position;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Move upwards in world space
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;
        // (Optional) face the camera
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0); // flip, so it faces correctly
        }
    }
}
