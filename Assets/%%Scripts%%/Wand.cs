
using UnityEngine;

public class Wand : MonoBehaviour
{
	public float damage = 10f;
	public float range = 100f;
    public float impactForce = 50f;
    public float fireRate = 15f;

	public Camera fpsCam;
    public ParticleSystem magicFlash;
    public GameObject Impact;

    private float nextTimeToFire = 0f;


    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
        {
        	nextTimeToFire = Time.time + 1f/fireRate;
            Shoot();
        }
    }
    void Shoot()
    {
        magicFlash.Play();
        
    	RaycastHit hit;
    	if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
    	{
    		Debug.Log(hit.transform.name);

            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }

            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }

            GameObject impactGO = Instantiate(Impact, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(impactGO, 2f);
    	}
                if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);

            DragonTarget Dragontarget = hit.transform.GetComponent<DragonTarget>();
            if (Dragontarget != null)
            {
                Dragontarget.TakeDamage(damage);
            }

            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }

            GameObject impactGO = Instantiate(Impact, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(impactGO, 2f);
        }
    }

}
