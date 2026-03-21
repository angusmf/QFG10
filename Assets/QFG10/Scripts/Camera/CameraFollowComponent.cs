using Unity.Cinemachine;
using Mirror;
using QFG10.Network;
using UnityEngine;

namespace QFG10.Graphics
{
    public class CameraFollowComponent : MonoBehaviour
    {
        private CinemachineBrain brain;

        private void Awake()
        {
            brain = GetComponent<CinemachineBrain>();
        }

        private void OnEnable()
        {
            QFGNetworkPlayer.OnControlledCharacterChanged += HandleControlledCharacterChanged;
        }

        private void OnDisable()
        {
            QFGNetworkPlayer.OnControlledCharacterChanged -= HandleControlledCharacterChanged;
        }

        private void HandleControlledCharacterChanged(NetworkIdentity oldCharacter, NetworkIdentity newCharacter)
        {
            if (NetworkClient.localPlayer == null) return;
            var localPlayer = NetworkClient.localPlayer.GetComponent<QFGNetworkPlayer>();
            if (localPlayer == null) return;
            if (localPlayer.controlledCharacter != newCharacter) return;

            var activeVcam = brain.ActiveVirtualCamera as CinemachineCamera;
            if (activeVcam != null)
                activeVcam.Target.TrackingTarget = newCharacter != null ? newCharacter.transform : null;
        }
    }
}