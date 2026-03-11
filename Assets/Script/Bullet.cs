using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Bullet : MonoBehaviour
{
    [SerializeField] BulletInfo info;
    Rigidbody rb;
    PhotonView pv;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pv = GetComponent<PhotonView>();
        info.render = gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (pv.IsMine) return;
        if (other.CompareTag("Player"))
        {
            other.GetComponentInParent<PlayerSettings>().TakeDamage(info.damage);
            PhotonNetwork.Destroy(gameObject);
        }
    }

    public void StartMove(Vector3 dir)
    {
        rb.velocity = dir * info.speed;
    }
}
