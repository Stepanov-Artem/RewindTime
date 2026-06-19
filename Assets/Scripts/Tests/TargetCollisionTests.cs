using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using static UnityEngine.GraphicsBuffer;

public class TargetCollisionTests
{
    [UnityTest]
    public IEnumerator Target_AddsScore_WhenHitByBullet()
    {
        // Arrange
        var scoreCounterObject = new GameObject("ScoreCounter");
        var scoreCounter = scoreCounterObject.AddComponent<ScoreCounter>();

        var targetObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        targetObject.AddComponent<Rigidbody>().isKinematic = true;

        var target = targetObject.AddComponent<Target>();

        var bulletObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bulletObject.tag = "Bullet";

        var bulletRb = bulletObject.AddComponent<Rigidbody>();
        bulletObject.transform.position = new Vector3(0, 0, -5);

        int initialScore = scoreCounter.Score;

        // Act
        bulletRb.linearVelocity = Vector3.forward * 20f;

        yield return new WaitForSeconds(0.5f);

        // Assert
        Assert.AreEqual(initialScore + 1, scoreCounter.Score);
    }
}
