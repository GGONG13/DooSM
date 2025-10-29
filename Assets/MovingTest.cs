using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MovingTest : MonoBehaviour
{
    public GameObject S;
    public GameObject E;
    public Rigidbody rb;
    public Transform StartPoint;
    public Transform EndPoint;
    public float Speed = 1f;
    private float time = 3f;
    private bool isMoving = false;

    private void Start()
    {
        S.GetComponent<Renderer>().enabled = false;
        E.GetComponent<Renderer>().enabled = false;

        this.gameObject.transform.position = StartPoint.position;

        // 중력 비활성화 & 키네마틱 활성화
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    void FixedUpdate()
    {
        if (isMoving && time < 1f)
        {
            time += Time.fixedDeltaTime * Speed;
            Vector3 newPos = Vector3.Lerp(StartPoint.position, EndPoint.position, time);
            rb.MovePosition(newPos);
        }
    }

    public void StartMoving()
    {
        isMoving = true;
        time = 0f;
    }
}