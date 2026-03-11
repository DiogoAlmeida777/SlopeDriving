using UnityEngine;
using UnityEngine.UIElements;

public class HitCount : MonoBehaviour
{
    private int hits = 0;

    public UIDocument uIDocument;

    private Label hitsLabel;

    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) Debug.LogWarning("CarController needs a Rigidbody.");
        hitsLabel = uIDocument.rootVisualElement.Q<Label>("HitsLabel");
    }

    // Update is called once per frame
    void Update()
    {
        hitsLabel.text = $"Hits: {hits}";
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            hits++;
        }
    }
}
