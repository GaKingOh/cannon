using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gunController : MonoBehaviour
{
    // Start is called before the first frame update
    public float degPerSec = 180f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 12f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, degPerSec * Time.deltaTime);

        if(Input.GetKeyDown(KeyCode.Space)) {
            GameObject tmp = Instantiate(bulletPrefab,firePoint.position,Quaternion.identity);
            tmp.GetComponent<bulletController>().init(firePoint.transform.right, bulletSpeed);
        }
    }
}
