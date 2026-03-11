using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;

public class PlayerSettings : MonoBehaviourPunCallbacks
{
    [SerializeField] int health = 100;
    int maxhealth;
    [SerializeField] Slider healthBar;
    PhotonView pv;

    private void Awake()
    {
        pv = GetComponent<PhotonView>();
    }
    private void Start()
    {
        maxhealth = health;
        healthBar.maxValue = maxhealth;
        healthBar.value = health;
    }

    [PunRPC]

    public void UpdateHealth(int value)
    {
        health -= value;
        if(health <= 0)
        {
            health = maxhealth;
            GetComponentInChildren<PlayerController>().Respawn();
        }
        healthBar.value = health;
    }

    public void TakeDamage(int damage)
    {
        pv.RPC(nameof(UpdateHealth), RpcTarget.All, damage);
    }
}
