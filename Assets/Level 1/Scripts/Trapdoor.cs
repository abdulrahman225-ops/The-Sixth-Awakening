using System.Collections;
using UnityEngine;

[RequireComponent(typeof(HingeJoint2D))]
public class Trapdoor : MonoBehaviour
{
    HingeJoint2D hinge;
    bool open;

    void Awake()
    {
        hinge = GetComponent<HingeJoint2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (open || !collision.gameObject.CompareTag("Player")) return;
        if (collision.GetContact(0).point.y < transform.position.y) return;
        StartCoroutine(OpenAndClose());
    }

    IEnumerator OpenAndClose()
    {
        open = true;
        var motor = hinge.motor;
        hinge.motor = new JointMotor2D { motorSpeed = 100f, maxMotorTorque = motor.maxMotorTorque };
        yield return new WaitForSeconds(1.75f);
        hinge.motor = new JointMotor2D { motorSpeed = -100f, maxMotorTorque = motor.maxMotorTorque };
        yield return new WaitForSeconds(1f);
        hinge.motor = motor;
        open = false;
    }
}
