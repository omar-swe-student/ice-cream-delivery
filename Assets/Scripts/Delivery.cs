using UnityEngine;

public class Delivery : MonoBehaviour
{
    bool hasPackage;
   [SerializeField] float delayTime=1f;
    
     void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("package")&& hasPackage==false){
            hasPackage=true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject,delayTime);
             Debug.Log("Pick up Package");
        }
       else if(collision.CompareTag("customer")&&hasPackage==true)
        {
            hasPackage=false;
            GetComponent<ParticleSystem>().Stop();
            Debug.Log("deliverd package");
        }
       
    }
}
