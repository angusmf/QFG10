using System;
using Mirror;
using Newtonsoft.Json.Linq;
using QFG10.Persistence;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityFlipNetwork : NetworkBehaviour, ISaveable
    {
        [SyncVar(hook = nameof(OnFlippedChanged))]
        private bool flipped;
        public bool Flipped => flipped;

        public event Action<bool> OnFlipped;

        public string SaveKey => $"{this.FindComponent<RuntimeStableId>()?.StableId ?? this.FindComponent<SceneStableId>()?.StableId}:{GetType().Name}";
        public string PrefabKey => null;

        public override void OnStartServer()
        {
            base.OnStartServer();
            SaveManager.Instance.Register(this);
        }

        private void OnDestroy()
        {
            SaveManager.Instance.Unregister(this);
        }

        public override void OnStartClient()
        {
            OnFlipped?.Invoke(flipped);
        }

        public void SetFlipped(bool value)
        {
            if (isServer)
            {
                flipped = value;
                OnFlipped?.Invoke(value);
            }
            else
            {
                OnFlipped?.Invoke(value);
                CmdSetFlipped(value);
            }
        }

        [Command]
        private void CmdSetFlipped(bool value)
        {
            flipped = value;
            OnFlipped?.Invoke(value);
        }

        private void OnFlippedChanged(bool oldValue, bool newValue)
        {
            OnFlipped?.Invoke(newValue);
        }

        public JObject Save()
        {
            return new JObject { ["flipped"] = flipped };
        }

        public void Load(JObject data)
        {
            SetFlipped(data["flipped"].Value<bool>());
        }
    }
}