using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ShieldBash
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        public IReadOnlyList<ShieldBashPlayer> Players => players;

        [Header("Match")]
        [Range(1, 6)] public int humanPlayers = 1;
        public bool fillBots = true;
        [Range(0, 3)] public int selectedMap = 0;
        public int targetScore = 8;

        private readonly List<ShieldBashPlayer> players = new List<ShieldBashPlayer>();
        private readonly Dictionary<ShieldBashPlayer, int> scores = new Dictionary<ShieldBashPlayer, int>();
        private Text scoreboard;
        private Text mapLabel;
        private bool gameOver;
        private static int requestedMap = -1;

        private static readonly Color[] PlayerColors =
        {
            new Color(0.95f, 0.22f, 0.21f),
            new Color(0.20f, 0.50f, 0.95f),
            new Color(0.98f, 0.82f, 0.20f),
            new Color(0.25f, 0.82f, 0.38f),
            new Color(0.92f, 0.42f, 0.93f),
            new Color(0.20f, 0.86f, 0.86f)
        };

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Physics2D.gravity = Vector2.zero;
            if (requestedMap >= 0)
            {
                selectedMap = requestedMap;
            }

            BuildCamera();
            BuildMatch();
            BuildHud();
            RefreshHud();
        }

        private void Update()
        {
            if (UnityEngine.InputSystem.Keyboard.current == null)
            {
                return;
            }

            UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard.digit1Key.wasPressedThisFrame) LoadMap(0);
            if (keyboard.digit2Key.wasPressedThisFrame) LoadMap(1);
            if (keyboard.digit3Key.wasPressedThisFrame) LoadMap(2);
            if (keyboard.digit4Key.wasPressedThisFrame) LoadMap(3);
        }

        public void ScoreKnockout(ShieldBashPlayer attacker, ShieldBashPlayer victim)
        {
            if (attacker != null && attacker != victim)
            {
                scores[attacker] += 1;
                if (scores[attacker] >= targetScore && mapLabel != null)
                {
                    gameOver = true;
                    mapLabel.text = "P" + attacker.PlayerNumber + " wins!\nPress 1-4 for a new map";
                }
            }

            RefreshHud();
        }

        private void BuildMatch()
        {
            ShieldBashMap map = ShieldBashMapLibrary.Maps[Mathf.Clamp(selectedMap, 0, ShieldBashMapLibrary.Maps.Length - 1)];
            ArenaBuilder.Build(map);

            int totalPlayers = fillBots ? 6 : Mathf.Clamp(humanPlayers, 1, 6);
            int humans = Mathf.Clamp(humanPlayers, 1, totalPlayers);
            for (int i = 0; i < totalPlayers; i++)
            {
                bool isBot = i >= humans;
                SpawnPlayer(i + 1, isBot, map.Spawns[i % map.Spawns.Count]);
            }
        }

        private void SpawnPlayer(int playerNumber, bool isBot, Vector2 spawn)
        {
            GameObject playerObject = new GameObject(isBot ? "Bot " + playerNumber : "Player " + playerNumber);
            playerObject.AddComponent<Rigidbody2D>();
            playerObject.AddComponent<CircleCollider2D>();
            playerObject.AddComponent<SpriteRenderer>();
            ShieldBashPlayer player = playerObject.AddComponent<ShieldBashPlayer>();
            player.Initialize(this, playerNumber, isBot, PlayerColors[(playerNumber - 1) % PlayerColors.Length], spawn);
            players.Add(player);
            scores[player] = 0;
        }

        private void LoadMap(int mapIndex)
        {
            selectedMap = Mathf.Clamp(mapIndex, 0, ShieldBashMapLibrary.Maps.Length - 1);
            requestedMap = selectedMap;
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        private void BuildCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 5.8f;
            camera.backgroundColor = new Color(0.04f, 0.05f, 0.06f);
            camera.transform.position = new Vector3(0f, 0f, -10f);
        }

        private void BuildHud()
        {
            GameObject canvasObject = new GameObject("HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            scoreboard = CreateText(canvasObject.transform, "Scoreboard", new Vector2(16f, -16f), TextAnchor.UpperLeft);
            mapLabel = CreateText(canvasObject.transform, "Map Label", new Vector2(-16f, -16f), TextAnchor.UpperRight);
        }

        private Text CreateText(Transform parent, string name, Vector2 anchoredPosition, TextAnchor anchor)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent);
            Text text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 18;
            text.alignment = anchor;
            text.color = Color.white;

            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = anchor == TextAnchor.UpperRight ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = anchor == TextAnchor.UpperRight ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(360f, 180f);
            return text;
        }

        private void RefreshHud()
        {
            if (scoreboard == null)
            {
                return;
            }

            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            foreach (ShieldBashPlayer player in players)
            {
                builder.Append("P");
                builder.Append(player.PlayerNumber);
                builder.Append(player.IsBot ? " Bot  " : " Human  ");
                builder.Append(scores[player]);
                builder.Append("/");
                builder.Append(targetScore);
                builder.AppendLine();
            }

            scoreboard.text = builder.ToString();
            if (!gameOver)
            {
                ShieldBashMap map = ShieldBashMapLibrary.Maps[Mathf.Clamp(selectedMap, 0, ShieldBashMapLibrary.Maps.Length - 1)];
                mapLabel.text = map.Name + "\nPress 1-4 to switch maps";
            }
        }
    }
}
