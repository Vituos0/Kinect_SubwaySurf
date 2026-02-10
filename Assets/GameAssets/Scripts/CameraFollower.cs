using UnityEngine;

public class CameraFollower : MonoBehaviour
{

    [Header("Player to Follow")]
    public Transform[] players;


    [Header("Offset")]
    public Vector3 offset= new Vector3(0 ,2.6f, -5f);


    [Header("Follow Settings")]
    public float followSmoothness = .1f;
    public float rotationSmoothness = 5f;

    private Transform currenPlayer;
    private Vector3 currentVelocity= Vector3.zero;

    private void LateUpdate()
    {   
        UpdateTarget();
        if (currenPlayer == null) return;

        Vector3 desirePosition = currenPlayer.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, 
                                                desirePosition,
                                                ref currentVelocity,
                                                followSmoothness);
        Quaternion desireRotation = Quaternion.LookRotation(currenPlayer.position - transform.position);

        transform.rotation = Quaternion.Slerp(transform.rotation, 
                                              desireRotation, 
                                              rotationSmoothness * Time.deltaTime);
    }

    void UpdateTarget()
    {
        foreach (Transform player in players)
        {
            if (player!=null&&player.gameObject.activeInHierarchy)
            {
                currenPlayer = player;
                return;
            }
        }
        currenPlayer = null;
    }


}
