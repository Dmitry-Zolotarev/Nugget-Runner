using UnityEngine;

public class BonusRotation : MonoBehaviour
{
    public float speed;
    void FixedUpdate()
    {
        transform.Rotate(0, speed, Mathf.Sqrt(speed));
    }
}
