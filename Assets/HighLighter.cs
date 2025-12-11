using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HighLighter : MonoBehaviour
{
    public float rayLength = 10f;
    public float grabRange = 2f;
    public float pushForce = 500f;

    private float hitTimer = 0f;
    private SphereScript currentHitScript = null;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;
        // Vector3 forward = transform.TransformDirection(Vector3.forward) * 10;
        Debug.DrawRay(transform.position, transform.forward * rayLength, Color.green);

        if (Physics.Raycast(transform.position, transform.forward, out hit, rayLength))
        {
            // hit.collider.gameObject.GetComponent<SphereScript>().BeenHit();
            SphereScript sphereScript = hit.collider.gameObject.GetComponent<SphereScript>();
            if (sphereScript != null)
            {
                // sphereScript.BeenHit();
                if (hit.distance <= grabRange)
                {
                    if (currentHitScript != null && currentHitScript != sphereScript)
                    {
                        currentHitScript.ResetMaterial();
                        hitTimer = 0f;
                    }
                    currentHitScript = sphereScript;
                    hitTimer += Time.deltaTime;
                    if (hitTimer >= 10f)
                    {
                        sphereScript.DestroySphere();
                        currentHitScript = null;
                        hitTimer = 0f;
                    }
                    else if (hitTimer >= 5f)
                    {
                        sphereScript.ChangeToLongHitColor();
                    }
                    else
                    {
                        sphereScript.ChangeToHitColor();
                    }
                    if (Input.GetKeyDown(KeyCode.E) && hit.rigidbody != null)
                    {
                        hit.rigidbody.AddForce(transform.forward * pushForce, ForceMode.Impulse);
                        currentHitScript.ResetMaterial();
                        hitTimer = 0f;
                        currentHitScript = null;
                        Debug.Log("I've hit something!");
                    }
                }
                else
                {
                    if (currentHitScript != null)
                    {
                        currentHitScript.ResetMaterial();
                        hitTimer = 0f;
                        currentHitScript = null;
                    }
                }
            }       
        }
        else
        {
            if (currentHitScript != null)
            {
                currentHitScript.ResetMaterial();
                hitTimer = 0f;
                currentHitScript = null;
            }
        }
    }
}
