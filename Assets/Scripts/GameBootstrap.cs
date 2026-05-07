using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ShieldBash
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        public IReadOnlyList<ShieldBashPlayer> Players => players;

        [Header("Defaults")]
        [Range(1, 6)] public int humanPlayers = 1;
        [Range(0, 5)] public int botPlayers = 5;
        public BotDifficulty botDifficulty = BotDifficulty.Normal;
        public MatchMode matchMode = MatchMode.FreeForAll;
        public MatchLength matchLength = MatchLength.Standard;
        public VictoryCondition victoryCondition = VictoryCondition.Kills;
        public bool warmUpRound;
        public bool autoBalance;
        public bool pullBack = true;
        public bool homing;
        public PowerupRate powerupRate = PowerupRate.Normal;

        private readonly List<ShieldBashPlayer> players = new List<ShieldBashPlayer>();
        private readonly Dictionary<ShieldBashPlayer, int> scores = new Dictionary<ShieldBashPlayer, int>();
        private readonly int[] characterSelections = new int[6];
        private Text scoreboard;
        private Text mapLabel;
        private bool gameOver;
        private bool matchStarted;
        private GUIStyle titleStyle;
        private GUIStyle panelStyle;
        private GUIStyle labelStyle;
        private GUIStyle smallStyle;
        private bool initializedSelections;
        private int selectedMap;
        private int targetScore;
        private Camera mainCamera;
        private PartyCameraRig cameraRig;

        private static readonly CharacterLoadout[] Characters =
        {
            new CharacterLoadout("Bulwark", "Red shield", new Color(0.95f, 0.22f, 0.21f), 1f, 1f, 1f),
            new CharacterLoadout("Skimmer", "Blue shield", new Color(0.20f, 0.50f, 0.95f), 1f, 1f, 1f),
            new CharacterLoadout("Spark", "Gold shield", new Color(0.98f, 0.82f, 0.20f), 1f, 1f, 1f),
            new CharacterLoadout("Anchor", "Green shield", new Color(0.25f, 0.82f, 0.38f), 1f, 1f, 1f),
            new CharacterLoadout("Vortex", "Purple shield", new Color(0.92f, 0.42f, 0.93f), 1f, 1f, 1f),
            new CharacterLoadout("Glint", "Cyan shield", new Color(0.20f, 0.86f, 0.86f), 1f, 1f, 1f)
        };

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Physics2D.gravity = Vector2.zero;
            botPlayers = Mathf.Clamp(botPlayers, 0, 6 - humanPlayers);
            InitializeCharacterSelections();
            BuildCamera();
        }

        private void OnGUI()
        {
            if (matchStarted)
            {
                return;
            }

            EnsureGuiStyles();
            DrawSetupScreen();
        }

        private void Update()
        {
            if (!matchStarted || UnityEngine.InputSystem.Keyboard.current == null)
            {
                return;
            }

            UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }
        }

        public void ScoreKnockout(ShieldBashPlayer attacker, ShieldBashPlayer victim)
        {
            if (attacker != null && attacker != victim)
            {
                scores[attacker] += 1;
                if (scores[attacker] >= targetScore && mapLabel != null)
                {
                    gameOver = true;
                    mapLabel.text = "P" + attacker.PlayerNumber + " wins!\nPress Esc for setup";
                }
            }

            RefreshHud();
        }

        private void DrawSetupScreen()
        {
            float width = Mathf.Min(Screen.width - 36f, 960f);
            float left = (Screen.width - width) * 0.5f;
            GUILayout.BeginArea(new Rect(left, 24f, width, Screen.height - 48f), panelStyle);

            GUILayout.Label("Shield Bash", titleStyle);
            GUILayout.Label("A bright shield-brawler party setup. Pick fighters, AI, rules, and modifiers; the arena is randomized when the match starts.", labelStyle);
            GUILayout.Space(14f);

            GUILayout.BeginHorizontal();
            DrawCounter("Human Players", ref humanPlayers, 1, 6);
            botPlayers = Mathf.Clamp(botPlayers, 0, 6 - humanPlayers);
            DrawCounter("Bots", ref botPlayers, 0, 6 - humanPlayers);
            DrawDifficulty();
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            DrawEnumButton("Mode", matchMode, () => matchMode = (MatchMode)(((int)matchMode + 1) % 3));
            DrawEnumButton("Match Length", matchLength, () => matchLength = (MatchLength)(((int)matchLength + 1) % 3));
            DrawEnumButton("Victory", victoryCondition, () => victoryCondition = (VictoryCondition)(((int)victoryCondition + 1) % 2));
            DrawEnumButton("Powerups", powerupRate, () => powerupRate = (PowerupRate)(((int)powerupRate + 1) % 3));
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            warmUpRound = GUILayout.Toggle(warmUpRound, "Warm Up Round", GUILayout.Width(150f));
            autoBalance = GUILayout.Toggle(autoBalance, "Auto Balance", GUILayout.Width(140f));
            pullBack = GUILayout.Toggle(pullBack, "Pull Back Shield", GUILayout.Width(160f));
            homing = GUILayout.Toggle(homing, "Homing Throws", GUILayout.Width(145f));
            GUILayout.Label("Map: Random", smallStyle, GUILayout.Width(130f));
            GUILayout.EndHorizontal();

            GUILayout.Space(18f);
            GUILayout.Label("Character Slots", labelStyle);

            int total = humanPlayers + botPlayers;
            for (int i = 0; i < 6; i++)
            {
                bool active = i < total;
                bool bot = i >= humanPlayers && active;
                DrawCharacterSlot(i, active, bot);
            }

            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Total fighters: " + total + "/6", labelStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Start Match", GUILayout.Width(180f), GUILayout.Height(44f)))
            {
                StartMatch();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawCounter(string label, ref int value, int min, int max)
        {
            GUILayout.BeginVertical(GUILayout.Width(160f));
            GUILayout.Label(label, smallStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("-", GUILayout.Width(38f), GUILayout.Height(32f))) value = Mathf.Max(min, value - 1);
            GUILayout.Label(value.ToString(), labelStyle, GUILayout.Width(40f));
            if (GUILayout.Button("+", GUILayout.Width(38f), GUILayout.Height(32f))) value = Mathf.Min(max, value + 1);
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        private void DrawDifficulty()
        {
            GUILayout.BeginVertical(GUILayout.Width(170f));
            GUILayout.Label("Bot Difficulty", smallStyle);
            if (GUILayout.Button(botDifficulty.ToString(), GUILayout.Height(32f)))
            {
                botDifficulty = (BotDifficulty)(((int)botDifficulty + 1) % 3);
            }
            GUILayout.EndVertical();
        }

        private void DrawCharacterSlot(int index, bool active, bool bot)
        {
            CharacterLoadout character = Characters[characterSelections[index]];
            GUILayout.BeginHorizontal(GUILayout.Height(44f));
            GUILayout.Label(active ? "P" + (index + 1) + (bot ? " Bot" : " Human") : "P" + (index + 1) + " Empty", smallStyle, GUILayout.Width(100f));

            Color previous = GUI.color;
            GUI.color = active ? character.Color : Color.gray;
            GUILayout.Box("", GUILayout.Width(34f), GUILayout.Height(34f));
            GUI.color = previous;

            GUILayout.Label(active ? character.Name + " - " + character.Trait + " (cosmetic)" : "Add humans or bots to use this slot.", labelStyle, GUILayout.Width(390f));
            GUI.enabled = active;
            if (GUILayout.Button("<", GUILayout.Width(36f), GUILayout.Height(30f))) CycleCharacter(index, -1);
            if (GUILayout.Button(">", GUILayout.Width(36f), GUILayout.Height(30f))) CycleCharacter(index, 1);
            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }

        private void CycleCharacter(int slot, int direction)
        {
            characterSelections[slot] = (characterSelections[slot] + direction + Characters.Length) % Characters.Length;
        }

        private void StartMatch()
        {
            matchStarted = true;
            selectedMap = Random.Range(0, ShieldBashMapLibrary.Maps.Length);
            targetScore = ScoreForCurrentSettings();
            BuildMatch();
            BuildHud();
            RefreshHud();
        }

        private void BuildMatch()
        {
            ShieldBashMap map = ShieldBashMapLibrary.Maps[Mathf.Clamp(selectedMap, 0, ShieldBashMapLibrary.Maps.Length - 1)];
            ArenaBuilder.Build(map);

            int totalPlayers = Mathf.Clamp(humanPlayers + botPlayers, 1, 6);
            for (int i = 0; i < totalPlayers; i++)
            {
                bool isBot = i >= humanPlayers;
                SpawnPlayer(i + 1, isBot, Characters[characterSelections[i]], map.Spawns[i % map.Spawns.Count]);
            }

            if (cameraRig != null)
            {
                cameraRig.Initialize(mainCamera, players);
            }
        }

        private void SpawnPlayer(int playerNumber, bool isBot, CharacterLoadout character, Vector2 spawn)
        {
            GameObject playerObject = new GameObject(isBot ? "Bot " + playerNumber + " - " + character.Name : "Player " + playerNumber + " - " + character.Name);
            playerObject.AddComponent<Rigidbody2D>();
            playerObject.AddComponent<CircleCollider2D>();
            playerObject.AddComponent<SpriteRenderer>();
            ShieldBashPlayer player = playerObject.AddComponent<ShieldBashPlayer>();
            player.Initialize(this, playerNumber, isBot, character, botDifficulty, spawn);
            players.Add(player);
            scores[player] = 0;
        }

        private void BuildCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            mainCamera = cameraObject.AddComponent<Camera>();
            mainCamera.tag = "MainCamera";
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 6.2f;
            mainCamera.backgroundColor = new Color(0.49f, 0.78f, 0.96f);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            cameraRig = cameraObject.AddComponent<PartyCameraRig>();

            RenderSettings.ambientLight = new Color(0.62f, 0.68f, 0.78f);
            GameObject keyLight = new GameObject("Soft Key Light");
            Light light = keyLight.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.color = new Color(1f, 0.95f, 0.86f);
            keyLight.transform.rotation = Quaternion.Euler(38f, -28f, 0f);

            GameObject fillLight = new GameObject("Candy Fill Light");
            Light fill = fillLight.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.35f;
            fill.color = new Color(0.62f, 0.85f, 1f);
            fillLight.transform.rotation = Quaternion.Euler(-20f, 145f, 0f);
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
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 18;
            text.alignment = anchor;
            text.color = Color.white;

            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = anchor == TextAnchor.UpperRight ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = anchor == TextAnchor.UpperRight ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(390f, 180f);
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
                mapLabel.text = map.Name + "\nPress Esc for setup";
            }
        }

        private void DrawEnumButton<T>(string label, T value, System.Action onClick)
        {
            GUILayout.BeginVertical(GUILayout.Width(170f));
            GUILayout.Label(label, smallStyle);
            if (GUILayout.Button(value.ToString(), GUILayout.Height(32f)))
            {
                onClick();
            }
            GUILayout.EndVertical();
        }

        private int ScoreForCurrentSettings()
        {
            if (matchMode == MatchMode.GoldenShield)
            {
                if (matchLength == MatchLength.Quick) return 5;
                if (matchLength == MatchLength.Long) return 10;
                return 7;
            }

            if (victoryCondition == VictoryCondition.LastStanding)
            {
                if (matchLength == MatchLength.Quick) return 10;
                if (matchLength == MatchLength.Long) return 16;
                return 12;
            }

            if (matchLength == MatchLength.Quick) return 15;
            if (matchLength == MatchLength.Long) return 24;
            return 16;
        }

        private void EnsureGuiStyles()
        {
            if (titleStyle != null)
            {
                return;
            }

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 50,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.93f, 0.36f) }
            };

            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                normal = { textColor = Color.white },
                wordWrap = true
            };

            smallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                normal = { textColor = new Color(0.85f, 0.9f, 0.94f) }
            };

            panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(26, 26, 24, 24),
                normal = { textColor = Color.white }
            };
        }

        private void InitializeCharacterSelections()
        {
            if (initializedSelections)
            {
                return;
            }

            for (int i = 0; i < characterSelections.Length; i++)
            {
                characterSelections[i] = i % Characters.Length;
            }

            initializedSelections = true;
        }
    }
}
