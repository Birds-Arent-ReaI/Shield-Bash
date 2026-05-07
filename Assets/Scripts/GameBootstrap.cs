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
        private GUIStyle cardStyle;
        private GUIStyle bigButtonStyle;
        private GUIStyle pillButtonStyle;
        private GUIStyle slotStyle;
        private bool initializedSelections;
        private int selectedMap;
        private int targetScore;
        private Camera mainCamera;
        private PartyCameraRig cameraRig;
        private Texture2D whiteTexture;
        private Texture2D circleTexture;
        private const float MenuBaseWidth = 1280f;
        private const float MenuBaseHeight = 720f;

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
            Matrix4x4 previousMatrix = GUI.matrix;
            Vector2 canvas = BeginResponsiveGui();
            DrawMenuBackdrop(canvas);
            DrawSetupScreen(canvas);
            GUI.matrix = previousMatrix;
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

        private Vector2 BeginResponsiveGui()
        {
            float scale = Mathf.Min(Screen.width / MenuBaseWidth, Screen.height / MenuBaseHeight);
            scale = Mathf.Max(0.45f, scale);
            GUI.matrix = Matrix4x4.TRS(
                new Vector3((Screen.width - MenuBaseWidth * scale) * 0.5f, (Screen.height - MenuBaseHeight * scale) * 0.5f, 0f),
                Quaternion.identity,
                new Vector3(scale, scale, 1f));
            return new Vector2(MenuBaseWidth, MenuBaseHeight);
        }

        private void DrawSetupScreen(Vector2 canvas)
        {
            float margin = canvas.x < 900f ? 18f : 36f;
            float width = canvas.x - margin * 2f;
            GUILayout.BeginArea(new Rect(margin, 18f, width, canvas.y - 36f));

            GUILayout.BeginVertical(panelStyle);
            float logoSize = Mathf.Clamp(canvas.y * 0.16f, 72f, 112f);
            DrawShieldLogo(new Rect(width * 0.5f - logoSize * 0.5f, 8f, logoSize, logoSize), new Color(1f, 0.9f, 0.28f));
            GUILayout.Space(logoSize * 0.48f);
            GUILayout.Label("Shield Bash", titleStyle);
            GUILayout.Label("Build a couch-party clash, then smash into a random toy arena.", labelStyle);
            GUILayout.Space(12f);

            DrawSettingsCards(width);

            GUILayout.Space(10f);
            GUILayout.BeginVertical(cardStyle);
            GUILayout.Label("Choose Fighters", labelStyle);

            int total = humanPlayers + botPlayers;
            DrawCharacterGrid(total, width - 42f);
            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.BeginHorizontal();
            GUILayout.Label(total + " fighters ready", labelStyle, GUILayout.Width(220f));
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("START", bigButtonStyle, GUILayout.Width(260f), GUILayout.Height(62f)))
            {
                StartMatch();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void DrawSettingsCards(float availableWidth)
        {
            bool stacked = availableWidth < 940f;
            if (!stacked)
            {
                GUILayout.BeginHorizontal();
                DrawPlayersCard(330f);
                GUILayout.Space(14f);
                DrawRulesCard(360f);
                GUILayout.Space(14f);
                DrawModifiersCard();
                GUILayout.EndHorizontal();
                return;
            }

            GUILayout.BeginHorizontal();
            DrawPlayersCard((availableWidth - 12f) * 0.5f);
            GUILayout.Space(12f);
            DrawRulesCard((availableWidth - 12f) * 0.5f);
            GUILayout.EndHorizontal();
            GUILayout.Space(10f);
            DrawModifiersCard();
        }

        private void DrawPlayersCard(float width)
        {
            GUILayout.BeginVertical(cardStyle, GUILayout.Width(width));
            GUILayout.Label("Players", labelStyle);
            DrawCounter("Humans", ref humanPlayers, 1, 6, width - 30f);
            botPlayers = Mathf.Clamp(botPlayers, 0, 6 - humanPlayers);
            DrawCounter("Bots", ref botPlayers, 0, 6 - humanPlayers, width - 30f);
            DrawDifficulty(width - 30f);
            GUILayout.Label("Random arena after Start", smallStyle);
            GUILayout.EndVertical();
        }

        private void DrawRulesCard(float width)
        {
            GUILayout.BeginVertical(cardStyle, GUILayout.Width(width));
            GUILayout.Label("Rules", labelStyle);
            DrawEnumButton("Mode", matchMode, () => matchMode = (MatchMode)(((int)matchMode + 1) % 3), width - 30f);
            DrawEnumButton("Length", matchLength, () => matchLength = (MatchLength)(((int)matchLength + 1) % 3), width - 30f);
            DrawEnumButton("Victory", victoryCondition, () => victoryCondition = (VictoryCondition)(((int)victoryCondition + 1) % 2), width - 30f);
            DrawEnumButton("Powerups", powerupRate, () => powerupRate = (PowerupRate)(((int)powerupRate + 1) % 3), width - 30f);
            GUILayout.EndVertical();
        }

        private void DrawModifiersCard()
        {
            GUILayout.BeginVertical(cardStyle);
            GUILayout.Label("Modifiers", labelStyle);
            GUILayout.BeginHorizontal();
            warmUpRound = DrawTogglePill(warmUpRound, "Warm Up Round");
            autoBalance = DrawTogglePill(autoBalance, "Auto Balance");
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            pullBack = DrawTogglePill(pullBack, "Pull Back Shield");
            homing = DrawTogglePill(homing, "Homing Throws");
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        private void DrawCounter(string label, ref int value, int min, int max, float width)
        {
            GUILayout.BeginVertical(GUILayout.Width(Mathf.Max(160f, width)));
            GUILayout.Label(label, smallStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("-", pillButtonStyle, GUILayout.Width(46f), GUILayout.Height(38f))) value = Mathf.Max(min, value - 1);
            GUILayout.Label(value.ToString(), titleStyle, GUILayout.Width(58f), GUILayout.Height(38f));
            if (GUILayout.Button("+", pillButtonStyle, GUILayout.Width(46f), GUILayout.Height(38f))) value = Mathf.Min(max, value + 1);
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        private void DrawDifficulty(float width)
        {
            GUILayout.BeginVertical(GUILayout.Width(Mathf.Max(160f, width)));
            GUILayout.Label("Bot Difficulty", smallStyle);
            if (GUILayout.Button(botDifficulty.ToString(), pillButtonStyle, GUILayout.Height(38f)))
            {
                botDifficulty = (BotDifficulty)(((int)botDifficulty + 1) % 3);
            }
            GUILayout.EndVertical();
        }

        private void DrawCharacterGrid(int total, float availableWidth)
        {
            int columns = Mathf.Clamp(Mathf.FloorToInt(availableWidth / 148f), 2, 6);
            float slotWidth = Mathf.Clamp((availableWidth / columns) - 8f, 118f, 152f);
            for (int rowStart = 0; rowStart < 6; rowStart += columns)
            {
                GUILayout.BeginHorizontal();
                int rowEnd = Mathf.Min(rowStart + columns, 6);
                for (int i = rowStart; i < rowEnd; i++)
                {
                    bool active = i < total;
                    bool bot = i >= humanPlayers && active;
                    DrawCharacterSlot(i, active, bot, slotWidth);
                }

                GUILayout.EndHorizontal();
            }
        }

        private void DrawCharacterSlot(int index, bool active, bool bot, float width)
        {
            CharacterLoadout character = Characters[characterSelections[index]];
            float height = width < 132f ? 148f : 168f;
            GUILayout.BeginVertical(slotStyle, GUILayout.Width(width), GUILayout.Height(height));
            GUILayout.Label(active ? "P" + (index + 1) : "Empty", labelStyle);

            Color previous = GUI.color;
            GUI.color = active ? character.Color : Color.gray;
            Rect badge = GUILayoutUtility.GetRect(width * 0.62f, height * 0.35f);
            DrawShieldLogo(badge, active ? character.Color : Color.gray);
            GUI.color = previous;

            GUILayout.Label(active ? character.Name : "Add player", smallStyle);
            GUILayout.Label(active ? (bot ? "Bot" : "Human") : "Inactive", smallStyle);
            GUI.enabled = active;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("<", pillButtonStyle, GUILayout.Width(38f), GUILayout.Height(28f))) CycleCharacter(index, -1);
            if (GUILayout.Button(">", pillButtonStyle, GUILayout.Width(38f), GUILayout.Height(28f))) CycleCharacter(index, 1);
            GUILayout.EndHorizontal();
            GUI.enabled = true;
            GUILayout.EndVertical();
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

        private void DrawEnumButton<T>(string label, T value, System.Action onClick, float width)
        {
            GUILayout.BeginVertical(GUILayout.Width(Mathf.Max(160f, width)));
            GUILayout.Label(label, smallStyle);
            if (GUILayout.Button(value.ToString(), pillButtonStyle, GUILayout.Height(34f)))
            {
                onClick();
            }
            GUILayout.EndVertical();
        }

        private bool DrawTogglePill(bool value, string label)
        {
            Color previous = GUI.color;
            GUI.color = value ? new Color(1f, 0.92f, 0.3f) : new Color(0.75f, 0.85f, 1f);
            bool next = GUILayout.Toggle(value, label, pillButtonStyle, GUILayout.Height(34f));
            GUI.color = previous;
            return next;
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

            whiteTexture = MakeTexture(new Color(1f, 1f, 1f, 1f));
            circleTexture = MakeCircleTexture(96);

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 48,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.12f, 0.18f, 0.36f) }
            };

            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.12f, 0.18f, 0.36f) },
                wordWrap = true
            };

            smallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.22f, 0.27f, 0.42f) },
                wordWrap = true
            };

            panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(24, 24, 22, 22),
                normal = { background = MakeTexture(new Color(1f, 0.97f, 0.76f, 0.94f)) }
            };

            cardStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(14, 14, 12, 12),
                normal = { background = MakeTexture(new Color(1f, 1f, 1f, 0.86f)) }
            };

            slotStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(8, 8, 8, 8),
                margin = new RectOffset(5, 5, 4, 4),
                normal = { background = MakeTexture(new Color(0.92f, 0.96f, 1f, 0.9f)) }
            };

            bigButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 34,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.13f, 0.14f, 0.26f), background = MakeTexture(new Color(1f, 0.82f, 0.16f, 1f)) },
                hover = { textColor = Color.white, background = MakeTexture(new Color(0.95f, 0.28f, 0.33f, 1f)) },
                active = { textColor = Color.white, background = MakeTexture(new Color(0.18f, 0.62f, 0.96f, 1f)) }
            };

            pillButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.1f, 0.13f, 0.24f), background = MakeTexture(new Color(0.77f, 0.91f, 1f, 1f)) },
                hover = { textColor = new Color(0.1f, 0.13f, 0.24f), background = MakeTexture(new Color(1f, 0.9f, 0.34f, 1f)) },
                active = { textColor = Color.white, background = MakeTexture(new Color(0.94f, 0.3f, 0.39f, 1f)) }
            };
        }

        private void DrawMenuBackdrop(Vector2 canvas)
        {
            DrawRect(new Rect(0f, 0f, canvas.x, canvas.y), new Color(0.35f, 0.79f, 1f));
            DrawRect(new Rect(0f, canvas.y * 0.62f, canvas.x, canvas.y * 0.38f), new Color(0.55f, 0.92f, 0.58f));

            float t = Time.realtimeSinceStartup;
            Color[] colors =
            {
                new Color(1f, 0.33f, 0.32f),
                new Color(1f, 0.86f, 0.22f),
                new Color(0.2f, 0.65f, 1f),
                new Color(0.48f, 0.93f, 0.48f),
                new Color(0.88f, 0.42f, 1f)
            };

            for (int i = 0; i < 26; i++)
            {
                float x = Mathf.Repeat(i * 113f + Mathf.Sin(t * 0.8f + i) * 18f, canvas.x + 120f) - 60f;
                float y = 28f + (i % 7) * 72f + Mathf.Cos(t * 0.7f + i) * 10f;
                float size = 26f + (i % 4) * 11f;
                DrawCircle(new Rect(x, y, size, size), colors[i % colors.Length]);
            }

            for (int i = 0; i < 13; i++)
            {
                float x = i * (canvas.x / 12f) - 20f;
                Color flag = colors[(i + 2) % colors.Length];
                DrawRect(new Rect(x, 0f, 54f, 32f), flag);
                DrawCircle(new Rect(x + 13f, 22f, 28f, 28f), flag);
            }

            DrawShieldLogo(new Rect(36f, canvas.y - 176f, 138f, 138f), new Color(1f, 0.37f, 0.31f));
            DrawShieldLogo(new Rect(canvas.x - 174f, 84f, 118f, 118f), new Color(0.27f, 0.67f, 1f));
            DrawShieldLogo(new Rect(canvas.x - 214f, canvas.y - 164f, 146f, 146f), new Color(0.96f, 0.55f, 1f));
        }

        private void DrawShieldLogo(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = Color.Lerp(color, Color.white, 0.25f);
            GUI.DrawTexture(rect, circleTexture);
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x + rect.width * 0.18f, rect.y + rect.height * 0.1f, rect.width * 0.64f, rect.height * 0.78f), circleTexture);
            GUI.color = Color.white;
            DrawRect(new Rect(rect.x + rect.width * 0.41f, rect.y + rect.height * 0.18f, rect.width * 0.18f, rect.height * 0.58f), Color.white);
            DrawRect(new Rect(rect.x + rect.width * 0.28f, rect.y + rect.height * 0.42f, rect.width * 0.44f, rect.height * 0.14f), Color.white);
            GUI.color = previous;
        }

        private void DrawRect(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, whiteTexture);
            GUI.color = previous;
        }

        private void DrawCircle(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, circleTexture);
            GUI.color = previous;
        }

        private Texture2D MakeTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private Texture2D MakeCircleTexture(int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = size * 0.48f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01(radius - distance + 1f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return texture;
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
