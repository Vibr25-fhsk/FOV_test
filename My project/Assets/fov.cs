using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;


public class fov : MonoBehaviour
{
    public float radius = 5;
    [Range(1,360)]public float angle = 45;
    public LayerMask targetLayer;
    public LayerMask obstructionLayer;

    public GameObject playerRef;

    public bool CanSeePlayer{get; private set;}

 

    void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("Player");
        StartCoroutine (FOVCheck());
    }

    private IEnumerator FOVCheck()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);
        while(true)
        {
            yield return wait;
            FOV();
        }
        
        
    }
    
    private void FOV()
    {
        Collider2D[] rangeCheck = Physics2D.OverlapCircleAll(transform.position,radius, targetLayer);

        if(rangeCheck.Length > 0)
        {
            Transform target = rangeCheck[0].transform;
            Vector2 DirectionToTarget = (target.position - transform.position).normalized;
            if(Vector2.Angle(transform.up, DirectionToTarget)< angle / 2)
            {
                float DistanceToTarget = Vector2.Distance(transform.position, target.position);

                if(!Physics2D.Raycast(transform.position, DirectionToTarget, DistanceToTarget, obstructionLayer))
                {
                    CanSeePlayer = true;
                    Debug.Log(CanSeePlayer);
                }
                else
                {
                    CanSeePlayer = false;
                }
                
            }
            else
            {
                CanSeePlayer = false;
            }

        }
        else if(CanSeePlayer)
        {
            CanSeePlayer = false;
        }  
    }
    private void OnDrawGizmos()
    {
        
        UnityEditor.Handles.DrawWireDisc(transform.position,Vector3.forward,radius);
        Gizmos.color = Color.white;
        Vector3 angle1 = DirectionFromAngel(-transform.eulerAngles.z,-angle / 2);
        Vector3 angle2 = DirectionFromAngel(-transform.eulerAngles.z,angle / 2);
        
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position ,transform.position + angle1 * radius);
        Gizmos.DrawLine(transform.position ,transform.position + angle2 * radius);
        
        if(CanSeePlayer)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position ,playerRef.transform.position); 
        }
    }    private Vector2 DirectionFromAngel(float eulerY,float angleInDegrees)
    {
        angleInDegrees += eulerY;
        return new Vector2(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }

}
