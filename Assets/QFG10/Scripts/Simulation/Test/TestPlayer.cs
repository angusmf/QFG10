using QFG10.Input;
using Unity.Netcode;
using UnityEngine;

public class TestPlayer : NetworkBehaviour
{
    public float speed = .5f;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            Debug.Log("I am the owner of this object.");
        }
        else
        {
            Debug.Log("I am not the owner of this object.");
        }

        Debug.Log($"HasAuthority: {HasAuthority}, IsClient: {IsClient}, IsOwner: {IsOwner}");  
    }

    // Update is called once per frame
    void Update()
    {
        
        if (HasAuthority && PlayerInputManager.Instance != null && PlayerInputManager.Instance.JumpIsHeld && NetworkManager.Singleton != null && NetworkManager.Singleton.IsClient)
        {
            gameObject.transform.Translate(Vector2.left * Time.deltaTime * speed);
            Debug.Log("jump is held");
        }
    }
}
