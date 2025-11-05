using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class Animate : MonoBehaviour
{
    [SerializeField] private Transform head;
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;   
    [SerializeField] private GameObject gameUI;
    private PlayerController movement;
    private float head_dir = -1f;
    private float left_leg_dir = 1f;
    private float right_leg_dir = -1f;

    private void Start()
    {
        movement = GetComponent<PlayerController>();
    }
    void FixedUpdate()
    {
        if (!gameUI.activeSelf) Idle();
        else Run();
    }
    private void Idle()
    {
        float headRotationX = head.localEulerAngles.x;
        if (headRotationX > 180) headRotationX -= 360;
        if (headRotationX < -15) head_dir = 1;
        else if (headRotationX > 1) head_dir = -1;
        head.Rotate(head_dir * 0.15f, 0, 0);
    }
    private void Run()
    {
        // --- Head ---
        float headRotationX = head.localEulerAngles.x;
        if (headRotationX > 180) headRotationX -= 360;
        if (headRotationX < -15) head_dir = 1;
        else if (headRotationX > 1) head_dir = -1;
        // --- Left Leg ---
        float leftLegRotationX = leftLeg.localEulerAngles.x;
        if (leftLegRotationX > 180) leftLegRotationX -= 360;
        if (leftLegRotationX > 30) left_leg_dir = -1;
        else if (leftLegRotationX < -30) left_leg_dir = 1;
        // --- Right Leg ---
        float rightLegRotationX = rightLeg.localEulerAngles.x;
        if (rightLegRotationX > 180) rightLegRotationX -= 360;
        if (rightLegRotationX > 30) right_leg_dir = -1;
        else if (rightLegRotationX < -30) right_leg_dir = 1;
        // Нормализация направлений
        head_dir /= Mathf.Abs(head_dir);
        left_leg_dir /= Mathf.Abs(left_leg_dir);
        right_leg_dir /= Mathf.Abs(right_leg_dir);
        // Движение частей тела
        head.Rotate(head_dir * movement.speed * 0.15f, 0, 0);
        leftLeg.Rotate(left_leg_dir * movement.speed * 0.5f, 0, 0);
        rightLeg.Rotate(right_leg_dir * movement.speed * 0.5f, 0, 0);
    }
}
