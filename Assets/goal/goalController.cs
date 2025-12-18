using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform center;   // 대포
    public float a = 5f;
    public float b = 3f;
    public float orbitSpeed = 1f;

    float t;

    void Update()
    {
        // 공전 각도 증가
        t += orbitSpeed * Time.deltaTime;

        // 타원 공전
        Vector3 pos = center.position + new Vector3(
            a * Mathf.Cos(t),
            b * Mathf.Sin(t),
            0f
        );
        transform.position = pos;

        // ===== 핵심: 중심을 바라보는 회전 =====
        Vector2 dir = center.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f); // 또는 -90f

    }
}

