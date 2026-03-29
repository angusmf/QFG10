using Mirror;
using UnityEngine;

namespace QFG10.Simulation
{
    public class ControllableCollisionComponent : NetworkBehaviour
    {
        [SerializeField] private string passableLayer = "Controllable";
        [SerializeField] private string solidLayer = "ControllableSolid";

        [SyncVar(hook = nameof(OnSolidChanged))]
        [SerializeField]
        private bool _solid = false;

        private KinematicBody _body;

        private void Awake()
        {
            _body = this.FindComponent<KinematicBody>();
            ApplyLayer(_solid);
        }

        private void ApplyLayer(bool solid)
        {
            gameObject.layer = LayerMask.NameToLayer(solid ? solidLayer : passableLayer);
            _body?.RefreshContactFilter();
        }
        public void SetSolid(bool solid)
        {
            //if (!isServer) return;
            if (!isOwned)
                _solid = solid;
            ApplyLayer(solid);
        }

        private void OnSolidChanged(bool oldValue, bool newValue)
        {
            ApplyLayer(newValue);
        }
    }
}