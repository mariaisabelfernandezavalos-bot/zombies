using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunController : MonoBehaviour
{
    
    public float fireRate = 0.5f;
    public float nextTimeTofire = 0f;
    public Camera playerCamera;
    public float range = 100f;
    private  AudioSource audio;
    public AudioClip shootAudio;
    public AudioClip reloadAudio;
    public AudioClip emptyAudio;
    public ParticleSystem muzzleFalsh;
    public Transform barrel;
    public ParticleSystem impactFX;
    // Update is called once per frame

    private void Start()
    {
        audio = GetComponent<AudioSource>();
    }
    void Update()
    {
      if(Input.GetButton("Fire1") && Time.time >= nextTimeTofire)
        {
            nextTimeTofire = Time.time + fireRate;
            audio.PlayOneShot(shootAudio);
            Shoot();
        }
    }

    void Shoot()
    {
        ParticleSystem muzzle = Instantiate(muzzleFalsh, barrel.position, barrel.rotation);
        Destroy(muzzle, 0.3f);
        Destroy(muzzle.gameObject, 0.3f);
        Vector3 direction =playerCamera.transform.forward;
        if(Physics.Raycast(playerCamera.transform.position ,direction, out RaycastHit hit, range))
        {
            Debug.Log("Hit: " + hit.collider.name);

            NPCMovement zombie = hit.collider.GetComponentInParent<NPCMovement>();
            if (zombie != null)
            {
                if (impactFX != null)
                {
                    ParticleSystem blood = Instantiate(impactFX, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(blood.gameObject, 0.3f);
                }
                zombie.Hit(hit.collider.name);
            }
           

        }
    }
}
