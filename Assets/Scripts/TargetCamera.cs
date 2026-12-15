using UnityEngine;

public class TargetCamera : MonoBehaviour {

    public GameObject target;

    void Start() {}

    // Update is called once per frame
    void Update() {
        if (target)
            transform.position = target.transform.position - new Vector3(0, 0, 10);
    }

}
