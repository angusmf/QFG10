//using Mirror;
//using Newtonsoft.Json.Linq;
//using QFG10.Input;
//using QFG10.Persistence;
//using QFG10.Simulation.Characters.Abilities;
//using QFG10.Simulation.Characters.Relationships;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;

//namespace QFG10.Simulation.Characters
//{
//    public class QFGHoverController : KinematicPhysicalObject, ISaveable
//    {
//        private List<AbilityBase> abilities;

//        private RelationshipParticipant relationshipParticipant;

//        public bool playerControllable { get; set; }

//        public string SaveKey => $"{GetComponent<RuntimeStableId>()?.StableId ?? GetComponent<SceneStableId>()?.StableId}:{GetType().Name}";
//        public string PrefabKey => GetComponent<RuntimeStableId>()?.PrefabKey;

//        private void Awake()
//        {
//            ControllerInput = isServer
//                ? new NpcInput()
//                : PlayerCharacterInput.Instance;

//            abilities = GetComponentsInChildren<AbilityBase>().ToList();
//            relationshipParticipant = GetComponent<RelationshipParticipant>();
//        }

//        public override void OnStartServer()
//        {
//            base.OnStartServer();
//            SaveManager.Instance.Register(this);
//        }

//        private void OnDestroy()
//        {
//            SaveManager.Instance.Unregister(this);
//        }

//        protected override void DoUpdate()
//        {
//            if (abilities == null) return;
//            if (relationshipParticipant != null && relationshipParticipant.CurrentHost != null) return;

//            foreach (var ability in abilities)
//                ability.UpdateAbility();
//        }

//        public JObject Save()
//        {
//            return new JObject
//            {
//                ["position"] = new JObject
//                {
//                    ["x"] = transform.position.x,
//                    ["y"] = transform.position.y,
//                    ["z"] = transform.position.z
//                }
//            };
//        }

//        public void Load(JObject data)
//        {
//            var pos = data["position"];
//            transform.position = new Vector3(
//                pos["x"].Value<float>(),
//                pos["y"].Value<float>(),
//                pos["z"].Value<float>()
//            );
//        }
//    }
//}