using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallImpact : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<MapComponents.BallReaction>())
            collision.gameObject.GetComponent<MapComponents.BallReaction>().OnBallImpactEvent.Invoke();
    }
}
