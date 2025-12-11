using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereScript : MonoBehaviour
{
    public Material hitMaterial;
    // public Material notHit;
    public Material longHitMaterial;
    public Material defaultMaterial;
    // private bool _isHit = false;
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        if (defaultMaterial == null)
        {
            defaultMaterial = _renderer.material;
        }
    }

    // Start is called before the first frame update
    /* void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_isHit)
        {
            // GetComponent<Renderer>().material = hit;
            _renderer.material = hit;
        }
        else
        {
            // GetComponent<Renderer>().material = notHit;
            _renderer.material = notHit;
        }
        _isHit = false;
    }
    public void BeenHit()
    {
        _isHit=true;
    }
    */
    public void ChangeToHitColor()
    {
        _renderer.material = hitMaterial;
    }
    public void ChangeToLongHitColor()
    {  
        _renderer.material = longHitMaterial;
    }
    public void DestroySphere()
    {
        Destroy(gameObject);
    }
    public void ResetMaterial()
    {
        _renderer.material = defaultMaterial;
    }
}

