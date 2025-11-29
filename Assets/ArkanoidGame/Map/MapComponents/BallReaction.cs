using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.GraphicsBuffer;

namespace MapComponents
{
    public class BallReaction : MonoBehaviour
    {
        public UnityEvent OnBallImpactEvent;
        public void AddPoints(int points) =>
            GameObject.FindObjectOfType<GameBehavior>().AddPoints(points);

        public void SubtractBrick() =>
            GameObject.FindObjectOfType<GameBehavior>().BrickDestroy();
    }
}