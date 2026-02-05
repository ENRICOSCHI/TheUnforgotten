using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingPlatformFan : MonoBehaviour
{
    [SerializeField]
    private AreaEffector2D areaEffector;
    [SerializeField]
    private float forceAngleIfTouchingPlayer = 100f;
    [SerializeField]
    private float forceMagnitudeIfTouchingPlayer = 20f;
    [SerializeField]
    private float defaultForceAngle = 25f;
    [SerializeField]
    private float defaultForceMagnitude = 15f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            areaEffector.forceAngle = forceAngleIfTouchingPlayer;
            areaEffector.forceMagnitude = forceMagnitudeIfTouchingPlayer;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            areaEffector.forceAngle = defaultForceAngle;
            areaEffector.forceMagnitude = defaultForceMagnitude;
        }
    }
}
