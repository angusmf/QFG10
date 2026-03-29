using Mirror;
using QFG10.Network;
using QFG10.Simulation.Characters;
using TMPro;
using UnityEngine;

namespace QFG10.Graphics
{
    public class CharacterLabelComponent : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = new Vector3(0f, 2.5f, 0f);
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private float fontSize = 36f;
        [SerializeField] private float outlineWidth = .25f;

        private TextMeshProUGUI nameText;
        private GameObject labelRoot;
        private NetworkIdentity myIdentity;
        private CharacterNameComponent nameComponent;
        private Camera mainCamera;

        private void Awake()
        {
            myIdentity = this.FindComponent<NetworkIdentity>();
            nameComponent = this.FindComponent<CharacterNameComponent>();
            mainCamera = Camera.main;
            CreateLabel();
            labelRoot.SetActive(false);
        }

        private void OnEnable()
        {
            QFGNetworkPlayer.OnControlledCharacterChanged += HandleControlledCharacterChanged;
        }

        private void OnDisable()
        {
            QFGNetworkPlayer.OnControlledCharacterChanged -= HandleControlledCharacterChanged;
        }

        private void CreateLabel()
        {
            labelRoot = new GameObject("CharacterLabel");
            labelRoot.transform.SetParent(transform.parent);
            labelRoot.transform.localPosition = offset;
            labelRoot.transform.localRotation = Quaternion.identity;

            // counteract parent scale so label always appears the same size
            Vector3 parentScale = transform.parent.lossyScale;
            labelRoot.transform.localScale = new Vector3(
                0.01f / parentScale.x,
                0.01f / parentScale.y,
                0.01f / parentScale.z
            );

            var canvas = labelRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = mainCamera;

            var canvasRect = labelRoot.FindComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(400f, 80f);

            var textGo = new GameObject("NameText");
            textGo.transform.SetParent(labelRoot.transform, false);

            nameText = textGo.AddComponent<TextMeshProUGUI>();
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.fontSize = fontSize;
            nameText.color = Color.white;
            nameText.fontStyle = FontStyles.Bold;

            if (font != null)
                nameText.font = font;

            // create a material instance to avoid modifying the shared material
            nameText.fontMaterial = new Material(nameText.fontMaterial);
            nameText.fontMaterial.EnableKeyword("OUTLINE_ON");
            nameText.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
            nameText.fontMaterial.SetColor(ShaderUtilities.ID_OutlineColor, Color.black);

            var textRect = textGo.FindComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }

        private void HandleControlledCharacterChanged(NetworkIdentity oldCharacter, NetworkIdentity newCharacter)
        {
            if (oldCharacter == myIdentity)
                labelRoot.SetActive(false);

            if (newCharacter == myIdentity)
            {
                UpdateLabel();
                labelRoot.SetActive(true);
            }
        }

        private void UpdateLabel()
        {
            string characterName = nameComponent != null ? nameComponent.CharacterName : "Unknown";

            bool isLocalPlayer = NetworkClient.localPlayer != null &&
                NetworkClient.localPlayer.FindComponent<QFGNetworkPlayer>()?.controlledCharacter == myIdentity;

            nameText.text = isLocalPlayer ? $"{characterName} *" : characterName;
        }
    }
}