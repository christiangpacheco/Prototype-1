using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private Vector3 playerCameraOffset = new Vector3(0, 6, -14);

    // Update is called once per frame
    void LateUpdate()
    {

        transform.position = player.transform.position + playerCameraOffset;
    }
}
