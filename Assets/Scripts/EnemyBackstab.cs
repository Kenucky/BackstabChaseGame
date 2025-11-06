using UnityEngine;
using System.Collections;

public class EnemyBackstabTarget : MonoBehaviour
{
    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        // Optional Rigidbody physics fall
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = true;

        float duration = 0.4f;
        float t = 0f;

        Quaternion startRot = transform.rotation;
        Quaternion endRot = startRot * Quaternion.Euler(90f, 0f, 0f);
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos - new Vector3(0, 0.5f, 0);

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.rotation = Quaternion.Slerp(startRot, endRot, t);
            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        rb.AddForce(Vector3.back * 2f, ForceMode.Impulse);
        Debug.Log("Enemy has fallen from backstab.");
    }
}
