using UnityEngine;

public class FreezeRotation : MonoBehaviour {
    
    void Start() {}

    void Update() {}

    void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("Respawn")) {
            Debug.Log("Detected");
            GetComponent<Rigidbody2D>().angularVelocity = 0;
        }
    }

}
