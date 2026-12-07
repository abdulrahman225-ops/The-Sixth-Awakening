using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 1: the trapdoor on the way to the arena. When Kael lands on it, the hinge motor
// swings it down for a moment and then closes it again, so he has to keep moving.
[RequireComponent(typeof(HingeJoint2D))]  // Unity adds a Hinge Joint 2D if the object has none
public class Trapdoor : MonoBehaviour  // the trapdoor script
{
    private HingeJoint2D hinge;  // the hinge the trapdoor swings on
    private bool open = false;  // true while the trapdoor is open

    void Awake()  // Awake runs before Start
    {
        hinge = GetComponent<HingeJoint2D>();  // find the Hinge Joint 2D
    }

    void OnCollisionEnter2D(Collision2D collision)  // called when something solid lands on the trapdoor
    {
        if (open || collision.gameObject.tag != "Player") return;  // ignore it if already open or if it is not the player
        if (collision.GetContact(0).point.y < transform.position.y) return; //only when landing on top
        StartCoroutine(OpenAndClose());  // open and close it
    }

    IEnumerator OpenAndClose()  // a coroutine: it can wait between steps
    {
        open = true;  // it is open now
        JointMotor2D motor = hinge.motor;  // remember the hinge's original motor
        hinge.motor = new JointMotor2D { motorSpeed = 100f, maxMotorTorque = motor.maxMotorTorque };  // turn the motor forwards: the trapdoor swings down
        yield return new WaitForSeconds(1.75f);  // stay open for 1.75 seconds
        hinge.motor = new JointMotor2D { motorSpeed = -100f, maxMotorTorque = motor.maxMotorTorque };  // turn the motor backwards: the trapdoor swings up
        yield return new WaitForSeconds(1f);  // wait 1 second for it to close
        hinge.motor = motor;  // put the original motor back
        open = false;  // it is closed again
    }
}
