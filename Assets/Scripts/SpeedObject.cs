using UnityEngine;

public class SpeedObject : MonoBehaviour {
    void Start() {}

    void Update() {}

    void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("Respawn"))
            other.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(1000, 0), ForceMode2D.Impulse);
    }
}
