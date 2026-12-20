using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Pinball3D.Editor
{
    /// <summary>
    /// Automatically generates all procedural textures, materials, animations, prefabs,
    /// lighting, physics, UI, URP pipeline settings, and the complete playable PinballMain.unity scene.
    /// </summary>
    public static class PinballSceneBuilder
    {
        private const string TexturesDir = "Assets/Textures";
        private const string MaterialsDir = "Assets/Materials";
        private const string AnimationsDir = "Assets/Animations";
        private const string PrefabsDir = "Assets/Prefabs";
        private const string ScenesDir = "Assets/Scenes";
        private const string SettingsDir = "Assets/Settings";

        [MenuItem("Tools/Pinball 3D/Rebuild Complete Scene & Assets")]
        public static void BuildAll()
        {
            EnsureDirectories();
            EnsureURPPipelineAsset();
            EnsurePinballTag();

            // 1. Generate Procedural Textures
            Texture2D playfieldTex = CreateAndSaveTexture("PlayfieldTex.png", GeneratePlayfieldTexture(1024, 1024));
            Texture2D woodTex = CreateAndSaveTexture("WoodCabinetTex.png", GenerateWoodTexture(512, 512));
            Texture2D bumperTex = CreateAndSaveTexture("BumperCapTex.png", GenerateBumperTexture(512, 512));
            Texture2D metalTex = CreateAndSaveTexture("MetalBrushedTex.png", GenerateMetalTexture(512, 512));

            AssetDatabase.Refresh();

            // 2. Create Materials
            Material playfieldMat = CreateOrUpdateMaterial("PlayfieldMat.mat", Color.white, playfieldTex, 0.25f, 0.72f, false, Color.black);
            Material woodMat = CreateOrUpdateMaterial("WoodCabinetMat.mat", Color.white, woodTex, 0.1f, 0.45f, false, Color.black);
            Material chromeMat = CreateOrUpdateMaterial("ChromeBallMat.mat", new Color(0.92f, 0.95f, 1f), metalTex, 0.95f, 0.92f, false, Color.black);
            Material metalRailMat = CreateOrUpdateMaterial("MetalRailMat.mat", new Color(0.75f, 0.8f, 0.88f), metalTex, 0.85f, 0.78f, false, Color.black);
            Material flipperMat = CreateOrUpdateMaterial("FlipperMat.mat", new Color(1f, 0.35f, 0.12f), null, 0.35f, 0.75f, true, new Color(1f, 0.28f, 0.05f) * 0.9f);
            Material bumperCyanMat = CreateOrUpdateMaterial("BumperCyanMat.mat", new Color(0.15f, 0.9f, 1f), bumperTex, 0.3f, 0.8f, true, new Color(0.05f, 0.85f, 1f) * 1.1f);
            Material bumperMagentaMat = CreateOrUpdateMaterial("BumperMagentaMat.mat", new Color(1f, 0.2f, 0.75f), bumperTex, 0.3f, 0.8f, true, new Color(1f, 0.1f, 0.65f) * 1.1f);
            Material bumperAmberMat = CreateOrUpdateMaterial("BumperAmberMat.mat", new Color(1f, 0.78f, 0.15f), bumperTex, 0.3f, 0.8f, true, new Color(1f, 0.65f, 0.05f) * 1.1f);
            Material dropTargetMat = CreateOrUpdateMaterial("DropTargetMat.mat", new Color(0.25f, 1f, 0.35f), null, 0.2f, 0.7f, true, new Color(0.2f, 1f, 0.3f) * 1.1f);
            Material slingshotMat = CreateOrUpdateMaterial("SlingshotMat.mat", new Color(1f, 0.22f, 0.6f), null, 0.25f, 0.75f, true, new Color(1f, 0.15f, 0.55f) * 0.95f);
            Material starMat = CreateOrUpdateMaterial("StarMascotMat.mat", new Color(1f, 0.86f, 0.2f), null, 0.6f, 0.88f, true, new Color(1f, 0.72f, 0.1f) * 1.3f);
            Material plungerMat = CreateOrUpdateMaterial("PlungerSpringMat.mat", new Color(0.95f, 0.68f, 0.25f), metalTex, 0.82f, 0.75f, false, Color.black);
            Material backglassMat = CreateOrUpdateMaterial("BackglassMat.mat", new Color(0.12f, 0.16f, 0.32f), null, 0.2f, 0.85f, true, new Color(0.15f, 0.45f, 0.95f) * 0.75f);
            Material spinnerMat = CreateOrUpdateMaterial("SpinnerMat.mat", new Color(0.3f, 0.95f, 1f), metalTex, 0.7f, 0.85f, true, new Color(0.1f, 0.8f, 1f) * 0.8f);

            // 3. Physics Materials
            PhysicsMaterial ballPhysMat = CreateOrUpdatePhysicsMaterial("BallPhysics.physicMaterial", 0.04f, 0.04f, 0.35f);
            PhysicsMaterial wallPhysMat = CreateOrUpdatePhysicsMaterial("WallPhysics.physicMaterial", 0.05f, 0.05f, 0.55f);
            PhysicsMaterial bumperPhysMat = CreateOrUpdatePhysicsMaterial("BumperPhysics.physicMaterial", 0.0f, 0.0f, 0.95f);

            // 4. Create Unity AnimationClip + AnimatorController for 3D Star Mascot
            AnimatorController starAnimController = CreateStarMascotAnimator();

            // 5. Create New Scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.11f, 0.13f, 0.2f);

            // 6. Create Root Managers
            GameObject managersObj = new GameObject("GameManagers");
            PinballGameManager gameManager = managersObj.AddComponent<PinballGameManager>();
            managersObj.AddComponent<PinballAudio>();
            LightingController lightingController = managersObj.AddComponent<LightingController>();

            // 7. Create Table Root (Tilted -10 degrees around X so +Z is higher, -Z is lower toward flippers)
            // NOTE: Do NOT attach a Rigidbody to tableRoot, otherwise Unity merges all child colliders
            // into a compound collider and stops sending OnCollisionEnter to PopBumper/Slingshot/DropTarget!
            GameObject tableRoot = new GameObject("PinballTable");
            tableRoot.transform.position = Vector3.zero;
            tableRoot.transform.rotation = Quaternion.Euler(-10f, 0f, 0f);

            // Playfield Board
            GameObject playfield = CreateBox("PlayfieldBoard", tableRoot.transform, new Vector3(0f, -0.2f, 0f), new Vector3(11.0f, 0.4f, 18.0f), playfieldMat, wallPhysMat);
            playfield.GetComponent<Collider>().material = ballPhysMat;

            // Invisible Glass Roof so ball never jumps out of cabinet
            GameObject glassRoof = new GameObject("GlassCeilingCollider");
            glassRoof.transform.SetParent(tableRoot.transform, false);
            glassRoof.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            BoxCollider roofCol = glassRoof.AddComponent<BoxCollider>();
            roofCol.size = new Vector3(11.2f, 0.2f, 18.2f);

            // Outer Wooden Cabinet Walls
            CreateBox("Wall_Left", tableRoot.transform, new Vector3(-5.25f, 0.45f, 0f), new Vector3(0.5f, 1.3f, 18.4f), woodMat, wallPhysMat);
            CreateBox("Wall_Right", tableRoot.transform, new Vector3(5.25f, 0.45f, 0f), new Vector3(0.5f, 1.3f, 18.4f), woodMat, wallPhysMat);
            CreateBox("Wall_Top", tableRoot.transform, new Vector3(0f, 0.45f, 9.0f), new Vector3(11.0f, 1.3f, 0.5f), woodMat, wallPhysMat);
            CreateBox("Wall_Bottom", tableRoot.transform, new Vector3(0f, 0.45f, -9.0f), new Vector3(11.0f, 1.3f, 0.5f), woodMat, wallPhysMat);

            // Backglass Marquee Cabinet Header
            GameObject backglass = CreateBox("BackglassMarquee", tableRoot.transform, new Vector3(0f, 3.0f, 9.25f), new Vector3(11.0f, 4.4f, 0.6f), woodMat, null);
            CreateBox("BackglassScreen", backglass.transform, new Vector3(0f, 0.1f, -0.32f), new Vector3(9.8f, 3.4f, 0.08f), backglassMat, null);

            // Decorative Legs under cabinet (in world space so they stand vertically)
            GameObject legsParent = new GameObject("CabinetLegs");
            CreateBox("Leg_FL", legsParent.transform, new Vector3(-4.8f, -4.2f, -8.2f), new Vector3(0.55f, 5.5f, 0.55f), metalRailMat, null);
            CreateBox("Leg_FR", legsParent.transform, new Vector3(4.8f, -4.2f, -8.2f), new Vector3(0.55f, 5.5f, 0.55f), metalRailMat, null);
            CreateBox("Leg_BL", legsParent.transform, new Vector3(-4.8f, -2.6f, 8.2f), new Vector3(0.55f, 8.5f, 0.55f), metalRailMat, null);
            CreateBox("Leg_BR", legsParent.transform, new Vector3(4.8f, -2.6f, 8.2f), new Vector3(0.55f, 8.5f, 0.55f), metalRailMat, null);

            // Plunger Lane Divider Wall (X = +3.95, Z from -8.7 to +5.1 -> length 13.8, center Z = -1.8)
            CreateBox("PlungerLaneDivider", tableRoot.transform, new Vector3(3.95f, 0.4f, -1.8f), new Vector3(0.25f, 0.85f, 13.8f), metalRailMat, wallPhysMat);

            // Curved Top Arch Guides (smoothly curve ball from plunger lane at X=+4.55 into upper playfield)
            BuildTopArch(tableRoot.transform, metalRailMat, wallPhysMat);

            // Inlane Angled Guides leading ball smoothly onto Left & Right Flippers (wide clearance, zero V-trap)
            CreateAngledWall("LeftInlaneGuide", tableRoot.transform, new Vector3(-5.0f, 0.35f, -4.45f), new Vector3(-2.95f, 0.35f, -6.45f), 0.22f, 0.72f, metalRailMat, wallPhysMat);
            CreateAngledWall("RightInlaneGuide", tableRoot.transform, new Vector3(3.8f, 0.35f, -4.45f), new Vector3(1.75f, 0.35f, -6.45f), 0.22f, 0.72f, metalRailMat, wallPhysMat);

            // Lower Drain Side Funnels (so balls going past edges funnel to drain)
            CreateAngledWall("LeftBottomFunnel", tableRoot.transform, new Vector3(-5.0f, 0.35f, -6.2f), new Vector3(-3.0f, 0.35f, -8.7f), 0.22f, 0.72f, woodMat, wallPhysMat);
            CreateAngledWall("RightBottomFunnel", tableRoot.transform, new Vector3(3.8f, 0.35f, -6.2f), new Vector3(1.8f, 0.35f, -8.7f), 0.22f, 0.72f, woodMat, wallPhysMat);

            // 8. Build Interactive 3D Assets (and save Prefabs!)
            // 8a. Pinball Sphere
            GameObject ball = CreatePinball(tableRoot.transform, new Vector3(4.55f, 0.34f, -6.9f), chromeMat, ballPhysMat);
            SavePrefab(ball, "PinballBall.prefab");

            GameObject spawnPoint = new GameObject("BallSpawnPoint");
            spawnPoint.transform.SetParent(tableRoot.transform, false);
            spawnPoint.transform.localPosition = new Vector3(4.55f, 0.34f, -6.9f);

            // 8b. Plunger
            PlungerController plunger = CreatePlunger(tableRoot.transform, new Vector3(4.55f, 0.32f, -8.15f), plungerMat, metalRailMat);
            SavePrefab(plunger.gameObject, "Plunger.prefab");

            // 8c. One-Way Gate at top of plunger lane
            CreateOneWayGate(tableRoot.transform, new Vector3(4.55f, 0.4f, 5.25f), metalRailMat);

            // 8d. Left & Right Flippers (connectedBody = null anchors cleanly to static world)
            FlipperController leftFlipper = CreateFlipper("LeftFlipper", tableRoot.transform, null, new Vector3(-2.85f, 0.34f, -6.5f), FlipperController.FlipperSide.Left, flipperMat, wallPhysMat);
            FlipperController rightFlipper = CreateFlipper("RightFlipper", tableRoot.transform, null, new Vector3(1.65f, 0.34f, -6.5f), FlipperController.FlipperSide.Right, flipperMat, wallPhysMat);
            SavePrefab(leftFlipper.gameObject, "Flipper.prefab");

            // 8e. Three Pop Bumpers (tight bouncy triangle for energetic ping-pong chains + Point Lights!)
            PopBumper b1 = CreatePopBumper("PopBumper_Cyan", tableRoot.transform, new Vector3(-2.0f, 0f, 4.15f), bumperCyanMat, metalRailMat, new Color(0.1f, 0.9f, 1f), bumperPhysMat);
            PopBumper b2 = CreatePopBumper("PopBumper_Magenta", tableRoot.transform, new Vector3(0.8f, 0f, 4.15f), bumperMagentaMat, metalRailMat, new Color(1f, 0.2f, 0.75f), bumperPhysMat);
            PopBumper b3 = CreatePopBumper("PopBumper_Amber", tableRoot.transform, new Vector3(-0.6f, 0f, 2.0f), bumperAmberMat, metalRailMat, new Color(1f, 0.72f, 0.1f), bumperPhysMat);
            SavePrefab(b1.gameObject, "PopBumper.prefab");

            // 8f. Two Slingshots angled parallel to inlanes so balls roll cleanly without getting trapped
            SlingshotKicker s1 = CreateSlingshot("Slingshot_Left", tableRoot.transform, new Vector3(-3.2f, 0.35f, -3.1f), -36f, slingshotMat, bumperPhysMat);
            SlingshotKicker s2 = CreateSlingshot("Slingshot_Right", tableRoot.transform, new Vector3(2.0f, 0.35f, -3.1f), 36f, slingshotMat, bumperPhysMat);
            SavePrefab(s1.gameObject, "Slingshot.prefab");

            // 8g. Three Drop Targets on Left Bank
            DropTarget[] dropTargets = new DropTarget[3];
            dropTargets[0] = CreateDropTarget("DropTarget_1", tableRoot.transform, new Vector3(-4.55f, 0.38f, 0.2f), dropTargetMat);
            dropTargets[1] = CreateDropTarget("DropTarget_2", tableRoot.transform, new Vector3(-4.55f, 0.38f, 1.45f), dropTargetMat);
            dropTargets[2] = CreateDropTarget("DropTarget_3", tableRoot.transform, new Vector3(-4.55f, 0.38f, 2.7f), dropTargetMat);
            SavePrefab(dropTargets[0].gameObject, "DropTarget.prefab");

            // 8h. Spinner Gate on Right Side
            SpinnerGate spinner = CreateSpinnerGate("SpinnerGate", tableRoot.transform, new Vector3(2.55f, 0.4f, 0.8f), spinnerMat, metalRailMat);
            SavePrefab(spinner.gameObject, "SpinnerGate.prefab");

            // 8i. Floating Animated 3D Star Mascot (uses Unity Animator + AnimationClip) + Rollover Bonus
            Light starLight;
            GameObject starMascot = CreateBonusStarMascot(tableRoot.transform, new Vector3(-0.6f, 1.65f, 6.7f), starMat, starAnimController, out starLight);
            SavePrefab(starMascot, "BonusStarMascot.prefab");
            CreateBonusRollover(tableRoot.transform, new Vector3(-0.6f, 0.12f, 6.7f), starMat, starLight);

            // 8j. Drain Zone Sensor
            CreateDrainZone(tableRoot.transform, new Vector3(-0.6f, 0.3f, -8.55f), new Vector3(8.6f, 1.0f, 0.9f));

            // 9. Lighting Setup (3 Distinct Types: Directional + 2 Spot Lights + 4 Point Lights)
            GameObject lightsRoot = new GameObject("LightingRig");

            // Type 1: Directional Key Light
            GameObject dirLightObj = new GameObject("Directional_KeyLight");
            dirLightObj.transform.SetParent(lightsRoot.transform);
            dirLightObj.transform.rotation = Quaternion.Euler(52f, -28f, 0f);
            Light dirLight = dirLightObj.AddComponent<Light>();
            dirLight.type = LightType.Directional;
            dirLight.color = new Color(0.75f, 0.82f, 1f);
            dirLight.intensity = 0.65f;
            dirLight.shadows = LightShadows.Soft;

            // Type 2: Spot Lights (Upper Bumper Spot + Lower Flipper Spot)
            Light spotUpper = CreateSpotLight("SpotLight_UpperBumpers", lightsRoot.transform, new Vector3(-0.6f, 10.5f, 3.8f), new Vector3(-0.6f, 0.5f, 3.5f), new Color(0.55f, 0.88f, 1f), 18f, 25f, 52f);
            Light spotLower = CreateSpotLight("SpotLight_FlipperZone", lightsRoot.transform, new Vector3(-0.6f, 9.5f, -6.5f), new Vector3(-0.6f, -1.0f, -5.5f), new Color(1f, 0.72f, 0.5f), 18f, 25f, 55f);

            lightingController.directionalKeyLight = dirLight;
            lightingController.spotLights = new[] { spotUpper, spotLower };
            lightingController.pointLights = new[] { b1.bumperLight, b2.bumperLight, b3.bumperLight, starLight };
            lightingController.ApplyLightingMode();

            // 10. Camera with Interactive Navigation
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.11f);
            cam.fieldOfView = 48f;
            camObj.AddComponent<AudioListener>();
            camObj.transform.position = new Vector3(0f, 14.5f, -13.5f);
            camObj.transform.LookAt(Vector3.zero);

            CameraRigController cameraRig = camObj.AddComponent<CameraRigController>();
            cameraRig.tableCenter = tableRoot.transform;
            cameraRig.ballTarget = ball.transform;

            // 11. Build Informative UI & Help/Petunjuk Penggunaan Overlay
            PinballHUD hud = BuildUI(leftFlipper, rightFlipper, plunger, lightingController);

            // 12. Wire GameManager References
            gameManager.ballRigidbody = ball.GetComponent<Rigidbody>();
            gameManager.ballSpawnPoint = spawnPoint.transform;
            gameManager.plunger = plunger;
            gameManager.dropTargets = dropTargets;
            gameManager.hud = hud;
            gameManager.cameraRig = cameraRig;

            // 13. Save Scene and add to Build Settings
            string scenePath = Path.Combine(ScenesDir, "PinballMain.unity").Replace("\\", "/");
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[PinballSceneBuilder] Successfully generated all assets, prefabs, animations, and PinballMain.unity!");
        }

        private static void EnsureDirectories()
        {
            string[] dirs = { TexturesDir, MaterialsDir, AnimationsDir, PrefabsDir, ScenesDir, SettingsDir };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        [MenuItem("Tools/Pinball 3D/Setup URP Pipeline")]
        public static void EnsureURPPipelineAsset()
        {
            if (!Directory.Exists(SettingsDir)) Directory.CreateDirectory(SettingsDir);

            string rendererPath = Path.Combine(SettingsDir, "PinballURPRenderer.asset").Replace("\\", "/");
            string pipelinePath = Path.Combine(SettingsDir, "PinballURPAsset.asset").Replace("\\", "/");

            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, rendererPath);
            }

            UniversalRenderPipelineAsset urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (urpAsset == null)
            {
                urpAsset = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(urpAsset, pipelinePath);
            }

            urpAsset.supportsHDR = true;
            urpAsset.shadowDistance = 50f;
            urpAsset.maxAdditionalLightsCount = 8;
            EditorUtility.SetDirty(urpAsset);
            EditorUtility.SetDirty(rendererData);

            // Assign URP to GraphicsSettings and every Quality Level so Built-In Pipeline warning is gone
            GraphicsSettings.defaultRenderPipeline = urpAsset;
            int prevQuality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urpAsset;
            }
            QualitySettings.SetQualityLevel(prevQuality, false);

            AssetDatabase.SaveAssets();
            Debug.Log("[PinballSceneBuilder] Universal Render Pipeline (URP) configured and assigned to Graphics & Quality Settings!");
        }

        private static void EnsurePinballTag()
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == "Pinball") return;
            }
            tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
            tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = "Pinball";
            tagManager.ApplyModifiedProperties();
        }

        #region Procedural Texture Generators

        private static Texture2D CreateAndSaveTexture(string fileName, Texture2D tex)
        {
            string path = Path.Combine(TexturesDir, fileName).Replace("\\", "/");
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(path, png);
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D GeneratePlayfieldTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color bgDark = new Color(0.06f, 0.09f, 0.17f);
            Color bgMid = new Color(0.1f, 0.14f, 0.25f);
            Color gridLine = new Color(0.14f, 0.35f, 0.55f);
            Color neonCyan = new Color(0.1f, 0.88f, 1f);
            Color neonMagenta = new Color(1f, 0.22f, 0.68f);
            Color neonGold = new Color(1f, 0.8f, 0.2f);

            for (int y = 0; y < h; y++)
            {
                float v = (float)y / h;
                for (int x = 0; x < w; x++)
                {
                    float u = (float)x / w;
                    Color c = Color.Lerp(bgDark, bgMid, v * 0.8f);

                    // Subtle cyber grid
                    if (x % 64 < 2 || y % 64 < 2)
                    {
                        c = Color.Lerp(c, gridLine, 0.35f);
                    }

                    // Center starburst rings around playfield center (u=0.45, v=0.52)
                    float dx = (u - 0.45f) * 1.0f;
                    float dy = (v - 0.54f) * 1.4f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (Mathf.Abs(dist - 0.18f) < 0.008f || Mathf.Abs(dist - 0.30f) < 0.006f)
                    {
                        c = Color.Lerp(c, neonCyan, 0.75f);
                    }

                    // Chevron arrows pointing upward in center lane
                    float cx = Mathf.Abs(u - 0.45f);
                    for (int i = 0; i < 3; i++)
                    {
                        float arrowY = 0.26f + i * 0.07f;
                        if (cx < 0.07f && Mathf.Abs((v - arrowY) + cx * 0.9f) < 0.012f)
                        {
                            c = Color.Lerp(c, neonGold, 0.85f);
                        }
                    }

                    // Plunger lane neon stripe on right side (u ~ 0.86 to 0.95)
                    if (u > 0.865f && u < 0.945f)
                    {
                        c = Color.Lerp(bgDark, new Color(0.14f, 0.1f, 0.22f), 0.7f);
                        if (((y / 32) % 2 == 0) && Mathf.Abs(u - 0.905f) < 0.008f)
                        {
                            c = neonMagenta;
                        }
                    }

                    // Border neon trim
                    if (u < 0.015f || u > 0.985f || v < 0.015f || v > 0.985f)
                    {
                        c = neonCyan;
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateWoodTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color baseWood = new Color(0.28f, 0.14f, 0.08f);
            Color darkGrain = new Color(0.16f, 0.07f, 0.04f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = (float)x / w;
                    float v = (float)y / h;
                    float n = Mathf.PerlinNoise(u * 18f, v * 3.5f);
                    float rings = Mathf.Sin((u * 26f + n * 4.5f) * Mathf.PI) * 0.5f + 0.5f;
                    Color c = Color.Lerp(darkGrain, baseWood, rings * 0.75f + n * 0.25f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateBumperTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x / (float)w) - 0.5f;
                    float dy = (y / (float)h) - 0.5f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float angle = Mathf.Atan2(dy, dx);
                    float rays = Mathf.Sin(angle * 12f) * 0.5f + 0.5f;

                    Color c = Color.white;
                    if (r < 0.14f) c = new Color(1f, 0.95f, 0.8f);
                    else if (r < 0.22f) c = new Color(0.15f, 0.18f, 0.28f);
                    else if (r < 0.42f) c = Color.Lerp(new Color(0.75f, 0.85f, 1f), Color.white, rays);
                    else c = new Color(0.2f, 0.22f, 0.3f);

                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateMetalTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float streak = Mathf.PerlinNoise(0.5f, y * 0.35f);
                for (int x = 0; x < w; x++)
                {
                    float fine = Mathf.PerlinNoise(x * 0.04f, y * 0.45f);
                    float val = Mathf.Lerp(0.72f, 0.96f, streak * 0.6f + fine * 0.4f);
                    tex.SetPixel(x, y, new Color(val, val, val * 1.02f));
                }
            }
            tex.Apply();
            return tex;
        }

        #endregion

        #region Materials & Animations

        private static Material CreateOrUpdateMaterial(string fileName, Color color, Texture2D mainTex, float metallic, float smoothness, bool emissive, Color emissionColor)
        {
            string path = Path.Combine(MaterialsDir, fileName).Replace("\\", "/");
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mainTex != null)
            {
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", mainTex);
            }
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);

            if (emissive)
            {
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emissionColor);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static PhysicsMaterial CreateOrUpdatePhysicsMaterial(string fileName, float dynFriction, float staticFriction, float bounciness)
        {
            string path = Path.Combine(MaterialsDir, fileName).Replace("\\", "/");
            PhysicsMaterial pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (pm == null)
            {
                pm = new PhysicsMaterial();
                AssetDatabase.CreateAsset(pm, path);
            }
            pm.dynamicFriction = dynFriction;
            pm.staticFriction = staticFriction;
            pm.bounciness = bounciness;
            pm.bounceCombine = PhysicsMaterialCombine.Maximum;
            pm.frictionCombine = PhysicsMaterialCombine.Minimum;
            EditorUtility.SetDirty(pm);
            return pm;
        }

        private static AnimatorController CreateStarMascotAnimator()
        {
            string clipPath = Path.Combine(AnimationsDir, "StarMascotIdle.anim").Replace("\\", "/");
            string ctrlPath = Path.Combine(AnimationsDir, "StarMascotController.controller").Replace("\\", "/");

            AnimationClip clip = new AnimationClip();
            clip.name = "StarMascotIdle";

            // Set looping on clip
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            // 1. Translation (bobbing Y)
            AnimationCurve posY = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(1f, 0.28f),
                new Keyframe(2f, 0f)
            );
            clip.SetCurve("StarBody", typeof(Transform), "localPosition.y", posY);

            // 2. Rotation (continuous 360 deg around Y)
            AnimationCurve rotY = AnimationCurve.Linear(0f, 0f, 2f, 360f);
            clip.SetCurve("StarBody", typeof(Transform), "localEulerAnglesRaw.y", rotY);

            // 3. Scaling (breathing pulse)
            AnimationCurve scalePulse = new AnimationCurve(
                new Keyframe(0f, 1.0f),
                new Keyframe(1f, 1.18f),
                new Keyframe(2f, 1.0f)
            );
            clip.SetCurve("StarBody", typeof(Transform), "localScale.x", scalePulse);
            clip.SetCurve("StarBody", typeof(Transform), "localScale.y", scalePulse);
            clip.SetCurve("StarBody", typeof(Transform), "localScale.z", scalePulse);

            AssetDatabase.CreateAsset(clip, clipPath);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState state = sm.AddState("IdleSpinBob");
            state.motion = clip;
            sm.defaultState = state;

            EditorUtility.SetDirty(clip);
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static void SavePrefab(GameObject obj, string fileName)
        {
            string path = Path.Combine(PrefabsDir, fileName).Replace("\\", "/");
            PrefabUtility.SaveAsPrefabAsset(obj, path);
        }

        #endregion

        #region 3D Table & Gameplay Object Builders

        private static GameObject CreateBox(string name, Transform parent, Vector3 localPos, Vector3 size, Material mat, PhysicsMaterial physMat)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localScale = size;
            obj.GetComponent<Renderer>().sharedMaterial = mat;
            Collider col = obj.GetComponent<Collider>();
            if (physMat != null) col.material = physMat;
            return obj;
        }

        private static GameObject CreateAngledWall(string name, Transform parent, Vector3 start, Vector3 end, float thickness, float height, Material mat, PhysicsMaterial physMat)
        {
            Vector3 diff = end - start;
            float length = diff.magnitude;
            Vector3 mid = (start + end) * 0.5f;

            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = mid;
            wall.transform.localRotation = Quaternion.LookRotation(diff.normalized, Vector3.up);
            wall.transform.localScale = new Vector3(thickness, height, length);
            wall.GetComponent<Renderer>().sharedMaterial = mat;
            if (physMat != null) wall.GetComponent<Collider>().material = physMat;
            return wall;
        }

        private static void BuildTopArch(Transform parent, Material mat, PhysicsMaterial physMat)
        {
            GameObject archParent = new GameObject("TopArchGuides");
            archParent.transform.SetParent(parent, false);

            // Smooth curved arc from right plunger lane exit (5.0, 5.2) around top (0, 8.75) to left wall (-5.0, 5.2)
            int segments = 12;
            Vector3 center = new Vector3(0f, 0.4f, 5.0f);
            float radiusX = 5.05f;
            float radiusZ = 3.75f;

            for (int i = 0; i < segments; i++)
            {
                float a0 = Mathf.Lerp(0f, Mathf.PI, (float)i / segments);
                float a1 = Mathf.Lerp(0f, Mathf.PI, (float)(i + 1) / segments);
                Vector3 p0 = center + new Vector3(Mathf.Cos(a0) * radiusX, 0f, Mathf.Sin(a0) * radiusZ);
                Vector3 p1 = center + new Vector3(Mathf.Cos(a1) * radiusX, 0f, Mathf.Sin(a1) * radiusZ);
                CreateAngledWall($"ArchSegment_{i}", archParent.transform, p0, p1, 0.28f, 0.85f, mat, physMat);
            }
        }

        private static GameObject CreatePinball(Transform parent, Vector3 localPos, Material chromeMat, PhysicsMaterial physMat)
        {
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Pinball";
            ball.tag = "Pinball";
            ball.transform.SetParent(parent, false);
            ball.transform.localPosition = localPos;
            ball.transform.localScale = Vector3.one * 0.64f;
            ball.GetComponent<Renderer>().sharedMaterial = chromeMat;
            ball.GetComponent<Collider>().material = physMat;

            Rigidbody rb = ball.AddComponent<Rigidbody>();
            rb.mass = 1.0f;
            rb.linearDamping = 0.04f;
            rb.angularDamping = 0.15f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            TrailRenderer trail = ball.AddComponent<TrailRenderer>();
            trail.time = 0.22f;
            trail.startWidth = 0.28f;
            trail.endWidth = 0.02f;
            trail.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            Gradient grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(0.2f, 0.9f, 1f), 0f), new GradientColorKey(new Color(1f, 0.2f, 0.8f), 1f) },
                new[] { new GradientAlphaKey(0.75f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            trail.colorGradient = grad;

            return ball;
        }

        private static PlungerController CreatePlunger(Transform parent, Vector3 localPos, Material springMat, Material metalMat)
        {
            GameObject root = new GameObject("SpringPlunger");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;

            // Trigger zone covering the lower plunger lane where the ball rests
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.15f, 1.2f);
            trigger.size = new Vector3(0.95f, 0.9f, 2.2f);

            // Visual rod that translates back when charging
            GameObject rod = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rod.name = "PlungerRod";
            rod.transform.SetParent(root.transform, false);
            rod.transform.localPosition = new Vector3(0f, 0f, 0.15f);
            rod.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            rod.transform.localScale = new Vector3(0.45f, 0.55f, 0.45f);
            rod.GetComponent<Renderer>().sharedMaterial = metalMat;
            Object.DestroyImmediate(rod.GetComponent<Collider>());

            // Spring coil visual that scales/compresses when charging
            GameObject spring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spring.name = "PlungerSpring";
            spring.transform.SetParent(root.transform, false);
            spring.transform.localPosition = new Vector3(0f, 0f, -0.35f);
            spring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            spring.transform.localScale = new Vector3(0.55f, 0.38f, 0.55f);
            spring.GetComponent<Renderer>().sharedMaterial = springMat;
            Object.DestroyImmediate(spring.GetComponent<Collider>());

            // Solid backstop behind ball
            GameObject backstop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backstop.name = "PlungerBackstop";
            backstop.transform.SetParent(root.transform, false);
            backstop.transform.localPosition = new Vector3(0f, 0.05f, 0.55f);
            backstop.transform.localScale = new Vector3(0.85f, 0.65f, 0.2f);
            backstop.GetComponent<Renderer>().sharedMaterial = springMat;

            PlungerController ctrl = root.AddComponent<PlungerController>();
            ctrl.plungerRodVisual = rod.transform;
            ctrl.springVisual = spring.transform;
            return ctrl;
        }

        private static void CreateOneWayGate(Transform parent, Vector3 localPos, Material metalMat)
        {
            GameObject gateRoot = new GameObject("OneWayGate");
            gateRoot.transform.SetParent(parent, false);
            gateRoot.transform.localPosition = localPos;

            BoxCollider trigger = gateRoot.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.1f, 0.9f, 1.3f);

            GameObject blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.name = "GateFlap";
            blocker.transform.SetParent(gateRoot.transform, false);
            blocker.transform.localPosition = new Vector3(0f, 0f, 0.35f);
            blocker.transform.localScale = new Vector3(0.95f, 0.65f, 0.1f);
            blocker.GetComponent<Renderer>().sharedMaterial = metalMat;

            OneWayGate gate = gateRoot.AddComponent<OneWayGate>();
            gate.solidBlocker = blocker.GetComponent<Collider>();
            gate.gateVisual = blocker.transform;
        }

        private static FlipperController CreateFlipper(string name, Transform parent, Rigidbody connectedTableRb, Vector3 pivotLocalPos, FlipperController.FlipperSide side, Material mat, PhysicsMaterial physMat)
        {
            GameObject flipperRoot = new GameObject(name);
            flipperRoot.transform.SetParent(parent, false);
            flipperRoot.transform.localPosition = pivotLocalPos;

            bool isLeft = side == FlipperController.FlipperSide.Left;
            flipperRoot.transform.localRotation = Quaternion.Euler(0f, isLeft ? 24f : -24f, 0f);

            Rigidbody rb = flipperRoot.AddComponent<Rigidbody>();
            rb.mass = 2.5f;
            rb.linearDamping = 0.05f;
            rb.angularDamping = 0.1f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            // Pivot cylinder visual
            GameObject pivotCyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pivotCyl.name = "PivotCap";
            pivotCyl.transform.SetParent(flipperRoot.transform, false);
            pivotCyl.transform.localPosition = Vector3.zero;
            pivotCyl.transform.localScale = new Vector3(0.58f, 0.36f, 0.58f);
            pivotCyl.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(pivotCyl.GetComponent<Collider>());

            // Flipper arm extending toward center
            float dir = isLeft ? 1f : -1f;
            GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.name = "FlipperArm";
            arm.transform.SetParent(flipperRoot.transform, false);
            arm.transform.localPosition = new Vector3(dir * 0.92f, 0f, 0f);
            arm.transform.localScale = new Vector3(1.88f, 0.62f, 0.38f);
            arm.GetComponent<Renderer>().sharedMaterial = mat;
            arm.GetComponent<Collider>().material = physMat;

            // Rounded tip
            GameObject tip = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tip.name = "FlipperTip";
            tip.transform.SetParent(flipperRoot.transform, false);
            tip.transform.localPosition = new Vector3(dir * 1.84f, 0f, 0f);
            tip.transform.localScale = new Vector3(0.38f, 0.31f, 0.38f);
            tip.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(tip.GetComponent<Collider>());

            HingeJoint hinge = flipperRoot.AddComponent<HingeJoint>();
            hinge.connectedBody = connectedTableRb;
            hinge.anchor = Vector3.zero;
            hinge.axis = Vector3.up;
            hinge.useLimits = true;
            hinge.useSpring = true;

            FlipperController ctrl = flipperRoot.AddComponent<FlipperController>();
            ctrl.side = side;
            ctrl.restAngle = 0f;
            ctrl.pressedAngle = isLeft ? -52f : 52f;
            ctrl.hitStrength = 16000f;
            ctrl.flipperDamper = 180f;

            return ctrl;
        }

        private static PopBumper CreatePopBumper(string name, Transform parent, Vector3 localPos, Material capMat, Material baseMat, Color lightColor, PhysicsMaterial bumperPhysMat)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;

            // Base cylinder with collider
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.name = "BumperBody";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.38f, 0f);
            body.transform.localScale = new Vector3(1.45f, 0.38f, 1.45f);
            body.GetComponent<Renderer>().sharedMaterial = baseMat;
            Object.DestroyImmediate(body.GetComponent<Collider>());

            // Glowing mushroom cap
            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cap.name = "BumperCap";
            cap.transform.SetParent(root.transform, false);
            cap.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            cap.transform.localScale = new Vector3(1.68f, 0.16f, 1.68f);
            cap.GetComponent<Renderer>().sharedMaterial = capMat;
            Object.DestroyImmediate(cap.GetComponent<Collider>());

            // Collider on root with high-bounciness PhysicsMaterial
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.45f, 0f);
            col.radius = 0.82f;
            col.height = 1.0f;
            col.material = bumperPhysMat;

            // Dynamic Point Light (Lighting type #3)
            GameObject lightObj = new GameObject("BumperPointLight");
            lightObj.transform.SetParent(root.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 1.25f, 0f);
            Light pt = lightObj.AddComponent<Light>();
            pt.type = LightType.Point;
            pt.color = lightColor;
            pt.range = 8.0f;
            pt.intensity = 4.5f;

            PopBumper bumper = root.AddComponent<PopBumper>();
            bumper.bumperLight = pt;
            bumper.glowRenderer = cap.GetComponent<Renderer>();
            bumper.baseEmissionColor = lightColor;
            return bumper;
        }

        private static SlingshotKicker CreateSlingshot(string name, Transform parent, Vector3 localPos, float yRot, Material mat, PhysicsMaterial physMat)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);
            obj.transform.localScale = new Vector3(0.45f, 0.7f, 2.15f);
            obj.GetComponent<Renderer>().sharedMaterial = mat;
            obj.GetComponent<Collider>().material = physMat;

            SlingshotKicker kicker = obj.AddComponent<SlingshotKicker>();
            kicker.stripRenderer = obj.GetComponent<Renderer>();
            return kicker;
        }

        private static DropTarget CreateDropTarget(string name, Transform parent, Vector3 localPos, Material mat)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localScale = new Vector3(0.28f, 0.72f, 0.92f);
            obj.GetComponent<Renderer>().sharedMaterial = mat;

            DropTarget dt = obj.AddComponent<DropTarget>();
            dt.targetCollider = obj.GetComponent<Collider>();
            dt.targetRenderer = obj.GetComponent<Renderer>();
            return dt;
        }

        private static SpinnerGate CreateSpinnerGate(string name, Transform parent, Vector3 localPos, Material bladeMat, Material frameMat)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;

            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.5f, 0.9f, 0.5f);

            // Side posts
            CreateBox("Post_L", root.transform, new Vector3(-0.78f, 0.1f, 0f), new Vector3(0.14f, 0.95f, 0.14f), frameMat, null);
            CreateBox("Post_R", root.transform, new Vector3(0.78f, 0.1f, 0f), new Vector3(0.14f, 0.95f, 0.14f), frameMat, null);

            // Spinning blade
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "SpinnerBlade";
            blade.transform.SetParent(root.transform, false);
            blade.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            blade.transform.localScale = new Vector3(1.35f, 0.65f, 0.08f);
            blade.GetComponent<Renderer>().sharedMaterial = bladeMat;
            Object.DestroyImmediate(blade.GetComponent<Collider>());

            SpinnerGate gate = root.AddComponent<SpinnerGate>();
            gate.spinnerBlade = blade.transform;
            return gate;
        }

        private static GameObject CreateBonusStarMascot(Transform parent, Vector3 localPos, Material starMat, AnimatorController controller, out Light starLight)
        {
            GameObject root = new GameObject("BonusStarMascot");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;

            GameObject starBody = new GameObject("StarBody");
            starBody.transform.SetParent(root.transform, false);

            // Compound 3D Star made from 3 intersecting rotated cubes (distinct sculptural 3D object)
            Vector3[] rots = { new Vector3(0, 0, 0), new Vector3(45, 45, 0), new Vector3(45, 0, 45) };
            for (int i = 0; i < rots.Length; i++)
            {
                GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
                part.name = $"StarCrystal_{i}";
                part.transform.SetParent(starBody.transform, false);
                part.transform.localRotation = Quaternion.Euler(rots[i]);
                part.transform.localScale = Vector3.one * 0.72f;
                part.GetComponent<Renderer>().sharedMaterial = starMat;
                Object.DestroyImmediate(part.GetComponent<Collider>());
            }

            Animator anim = root.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;

            GameObject lightObj = new GameObject("StarPointLight");
            lightObj.transform.SetParent(root.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            starLight = lightObj.AddComponent<Light>();
            starLight.type = LightType.Point;
            starLight.color = new Color(1f, 0.85f, 0.25f);
            starLight.range = 9.0f;
            starLight.intensity = 6.5f;

            return root;
        }

        private static void CreateBonusRollover(Transform parent, Vector3 localPos, Material mat, Light starLight)
        {
            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = "StarBonusRollover";
            pad.transform.SetParent(parent, false);
            pad.transform.localPosition = localPos;
            pad.transform.localScale = new Vector3(1.4f, 0.04f, 1.4f);
            pad.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(pad.GetComponent<Collider>());

            BoxCollider trigger = pad.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 4f, 0f);
            trigger.size = new Vector3(1.1f, 12f, 1.1f);

            BonusRollover rollover = pad.AddComponent<BonusRollover>();
            rollover.starLight = starLight;
        }

        private static void CreateDrainZone(Transform parent, Vector3 localPos, Vector3 size)
        {
            GameObject drain = new GameObject("DrainZone");
            drain.transform.SetParent(parent, false);
            drain.transform.localPosition = localPos;
            BoxCollider col = drain.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = size;
            drain.AddComponent<DrainZone>();
        }

        private static Light CreateSpotLight(string name, Transform parent, Vector3 pos, Vector3 lookAt, Color color, float intensity, float range, float spotAngle)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            obj.transform.position = pos;
            obj.transform.LookAt(lookAt);
            Light light = obj.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.spotAngle = spotAngle;
            light.shadows = LightShadows.Soft;
            return light;
        }

        #endregion

        #region UI Builder (HUD + Help Overlay + Mouse Play Controls)

        private static PinballHUD BuildUI(FlipperController leftFlipper, FlipperController rightFlipper, PlungerController plunger, LightingController lightingController)
        {
            // EventSystem for Mouse / UI interaction
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();

            // Main Canvas
            GameObject canvasObj = new GameObject("PinballCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            PinballHUD hud = canvasObj.AddComponent<PinballHUD>();
            hud.leftFlipper = leftFlipper;
            hud.rightFlipper = rightFlipper;
            hud.plunger = plunger;
            hud.lightingController = lightingController;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // --- TOP-LEFT SCORE PANEL ---
            RectTransform scorePanel = CreatePanel("ScorePanel", canvasObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -24), new Vector2(360, 175), new Color(0.06f, 0.09f, 0.16f, 0.85f));
            hud.scoreText = CreateText("ScoreText", scorePanel, uiFont, "SKOR: 0", 34, FontStyle.Bold, new Color(0.25f, 0.95f, 1f), TextAnchor.UpperLeft, new Vector2(18, -14), new Vector2(324, 44));
            hud.highScoreText = CreateText("HighScoreText", scorePanel, uiFont, "TERTINGGI: 0", 22, FontStyle.Normal, new Color(0.85f, 0.9f, 1f), TextAnchor.UpperLeft, new Vector2(18, -62), new Vector2(324, 32));
            hud.multiplierText = CreateText("MultiplierText", scorePanel, uiFont, "MULTIPLIER: x1", 22, FontStyle.Bold, new Color(1f, 0.85f, 0.25f), TextAnchor.UpperLeft, new Vector2(18, -98), new Vector2(324, 32));
            hud.ballsText = CreateText("BallsText", scorePanel, uiFont, "BOLA: ● ● ●", 24, FontStyle.Bold, new Color(1f, 0.45f, 0.55f), TextAnchor.UpperLeft, new Vector2(18, -134), new Vector2(324, 34));

            // --- TOP-RIGHT CONTROLS BAR ---
            RectTransform topRight = CreatePanel("TopRightControls", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -24), new Vector2(560, 118), new Color(0.06f, 0.09f, 0.16f, 0.85f));
            hud.cameraModeText = CreateText("CameraModeText", topRight, uiFont, "Kamera [C]: Arcade 3D", 20, FontStyle.Bold, Color.white, TextAnchor.UpperLeft, new Vector2(16, -12), new Vector2(330, 30));

            hud.cameraButton = CreateButton("CameraBtn", topRight, uiFont, "Ganti Kamera [C]", new Vector2(16, -54), new Vector2(165, 46), new Color(0.14f, 0.45f, 0.78f));
            hud.lightingButton = CreateButton("LightingBtn", topRight, uiFont, "Lampu [L]: Neon", new Vector2(190, -54), new Vector2(165, 46), new Color(0.45f, 0.25f, 0.72f));
            hud.lightingButtonText = hud.lightingButton.GetComponentInChildren<Text>();
            hud.helpButton = CreateButton("HelpBtn", topRight, uiFont, "? Bantuan [H]", new Vector2(364, -54), new Vector2(180, 46), new Color(0.12f, 0.65f, 0.42f));

            hud.muteButton = CreateButton("MuteBtn", topRight, uiFont, "Audio: ON", new Vector2(364, -10), new Vector2(86, 36), new Color(0.22f, 0.26f, 0.36f), 14);
            hud.muteButtonText = hud.muteButton.GetComponentInChildren<Text>();
            hud.restartButton = CreateButton("RestartBtn", topRight, uiFont, "Ulang", new Vector2(458, -10), new Vector2(86, 36), new Color(0.75f, 0.24f, 0.24f), 15);

            // --- CENTER NOTIFICATION BANNER ---
            hud.bannerText = CreateCenteredText("BannerText", canvasObj.transform, uiFont, "SIAP MELUNCUR!", 36, FontStyle.Bold, new Color(0.25f, 0.95f, 1f), new Vector2(0, 340), new Vector2(900, 60));

            // --- BOTTOM MOUSE CONTROLS & PLUNGER POWER METER ---
            // Left Flipper Mouse Button
            Button leftBtn = CreateCornerButton("LeftFlipperBtn", canvasObj.transform, uiFont, "◀ FLIPPER KIRI\n[A / ←]", new Vector2(0, 0), new Vector2(24, 24), new Vector2(210, 82), new Color(0.88f, 0.32f, 0.14f, 0.88f));
            hud.leftFlipperHold = leftBtn.gameObject.AddComponent<HoldButtonTrigger>();

            // Right Flipper Mouse Button
            Button rightBtn = CreateCornerButton("RightFlipperBtn", canvasObj.transform, uiFont, "FLIPPER KANAN ▶\n[D / →]", new Vector2(0, 0), new Vector2(248, 24), new Vector2(210, 82), new Color(0.88f, 0.32f, 0.14f, 0.88f));
            hud.rightFlipperHold = rightBtn.gameObject.AddComponent<HoldButtonTrigger>();

            // Launch Hold Button + Power Meter (Bottom-Right)
            RectTransform launchPanel = CreatePanel("LaunchPanel", canvasObj.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-24, 24), new Vector2(280, 140), new Color(0.06f, 0.09f, 0.16f, 0.85f));
            CreateText("PowerLabel", launchPanel, uiFont, "KEKUATAN PLUNGER", 17, FontStyle.Bold, new Color(0.85f, 0.9f, 1f), TextAnchor.UpperCenter, new Vector2(10, -10), new Vector2(260, 26));

            // Power Bar Background
            GameObject barBg = new GameObject("PowerBarBG");
            barBg.transform.SetParent(launchPanel, false);
            RectTransform barBgRt = barBg.AddComponent<RectTransform>();
            barBgRt.anchorMin = new Vector2(0, 1);
            barBgRt.anchorMax = new Vector2(0, 1);
            barBgRt.pivot = new Vector2(0, 1);
            barBgRt.anchoredPosition = new Vector2(18, -40);
            barBgRt.sizeDelta = new Vector2(244, 22);
            Image bgImg = barBg.AddComponent<Image>();
            bgImg.color = new Color(0.18f, 0.22f, 0.32f, 1f);

            // Power Bar Fill
            GameObject barFill = new GameObject("PowerBarFill");
            barFill.transform.SetParent(barBg.transform, false);
            RectTransform fillRt = barFill.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImg = barFill.AddComponent<Image>();
            fillImg.color = new Color(0.2f, 0.9f, 0.4f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 0f;
            hud.plungerFillImage = fillImg;

            Button launchBtn = CreateButton("LaunchHoldBtn", launchPanel, uiFont, "TAHAN & LEPAS [SPASI]", new Vector2(18, -74), new Vector2(244, 52), new Color(0.15f, 0.7f, 0.38f));
            hud.launchHold = launchBtn.gameObject.AddComponent<HoldButtonTrigger>();

            // --- HELP / PETUNJUK PENGGUNAAN MODAL ---
            RectTransform helpOverlay = CreateFullScreenModal("HelpPanel", canvasObj.transform, new Color(0.03f, 0.05f, 0.1f, 0.88f));
            RectTransform helpBox = CreateCenteredPanel("HelpBox", helpOverlay, new Vector2(920, 680), new Color(0.09f, 0.13f, 0.22f, 0.98f));

            CreateText("HelpTitle", helpBox, uiFont, "PETUNJUK PENGGUNAAN — NEON PINBALL 3D", 30, FontStyle.Bold, new Color(0.25f, 0.95f, 1f), TextAnchor.MiddleCenter, new Vector2(20, -18), new Vector2(880, 50));

            string helpBody =
                "KONTROL KEYBOARD:\n" +
                "  •  A / Panah Kiri / Z        : Flipper Kiri\n" +
                "  •  D / Panah Kanan / '/'     : Flipper Kanan\n" +
                "  •  SPASI (Tahan & Lepas)     : Tarik & Luncurkan Plunger\n" +
                "  •  C                         : Ganti Mode Kamera (Arcade / Follow / Top-Down / Free Orbit)\n" +
                "  •  L                         : Ganti Mode Pencahayaan (Neon Arcade / Studio Terang)\n" +
                "  •  H atau F1                 : Buka / Tutup Panduan ini\n" +
                "  •  Shift + R                 : Mulai Ulang Permainan\n\n" +
                "KONTROL MOUSE:\n" +
                "  •  Klik Kiri (Sisi Kiri/Kanan Layar) atau Tombol UI : Gerakkan Flipper\n" +
                "  •  Tahan & Lepas Tombol LAUNCH                      : Luncurkan Bola\n" +
                "  •  Klik Kanan + Seret (Drag)                        : Putar Kamera 3D (Orbit)\n" +
                "  •  Scroll Wheel                                     : Zoom In / Zoom Out Kamera\n\n" +
                "ATURAN SKOR:\n" +
                "  •  Pop Bumper: +100   |   Slingshot: +75   |   Spinner Gate: +50/putaran\n" +
                "  •  Drop Target: +150 (Jatuhkan ketiga target hijau untuk Bonus +500 & Multiplier +1x!)\n" +
                "  •  Star Bonus (di bawah Bintang 3D berputar): +250";

            CreateText("HelpBody", helpBox, uiFont, helpBody, 20, FontStyle.Normal, new Color(0.92f, 0.95f, 1f), TextAnchor.UpperLeft, new Vector2(40, -82), new Vector2(840, 500));

            hud.closeHelpButton = CreateButton("CloseHelpBtn", helpBox, uiFont, "TUTUP & MULAI BERMAIN [H]", new Vector2(280, -602), new Vector2(360, 56), new Color(0.14f, 0.65f, 0.42f), 20);
            hud.helpPanel = helpOverlay.gameObject;

            // --- GAME OVER MODAL ---
            RectTransform goOverlay = CreateFullScreenModal("GameOverPanel", canvasObj.transform, new Color(0.03f, 0.04f, 0.09f, 0.82f));
            RectTransform goBox = CreateCenteredPanel("GameOverBox", goOverlay, new Vector2(560, 340), new Color(0.12f, 0.14f, 0.24f, 0.98f));
            CreateText("GOTitle", goBox, uiFont, "GAME OVER", 42, FontStyle.Bold, new Color(1f, 0.35f, 0.4f), TextAnchor.MiddleCenter, new Vector2(20, -24), new Vector2(520, 60));
            hud.gameOverScoreText = CreateText("GOScore", goBox, uiFont, "Skor Akhir: 0\nSkor Tertinggi: 0", 26, FontStyle.Normal, Color.white, TextAnchor.MiddleCenter, new Vector2(20, -104), new Vector2(520, 110));
            hud.gameOverRestartButton = CreateButton("GORestartBtn", goBox, uiFont, "MAIN LAGI [R]", new Vector2(140, -246), new Vector2(280, 60), new Color(0.15f, 0.65f, 0.4f), 22);
            hud.gameOverPanel = goOverlay.gameObject;

            return hud;
        }

        private static RectTransform CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = anchorMin;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = obj.AddComponent<Image>();
            img.color = color;
            return rt;
        }

        private static RectTransform CreateFullScreenModal(string name, Transform parent, Color bgColor)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = obj.AddComponent<Image>();
            img.color = bgColor;
            return rt;
        }

        private static RectTransform CreateCenteredPanel(string name, Transform parent, Vector2 size, Color bgColor)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
            Image img = obj.AddComponent<Image>();
            img.color = bgColor;
            return rt;
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int fontSize, FontStyle style, Color color, TextAnchor align, Vector2 pos, Vector2 size)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text txt = obj.AddComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        private static Text CreateCenteredText(string name, Transform parent, Font font, string content, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text txt = obj.AddComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            Outline outline = obj.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.85f);
            outline.effectDistance = new Vector2(2, -2);
            return txt;
        }

        private static Button CreateButton(string name, Transform parent, Font font, string label, Vector2 pos, Vector2 size, Color bgColor, int fontSize = 17)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Image img = obj.AddComponent<Image>();
            img.color = bgColor;
            Button btn = obj.AddComponent<Button>();

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(obj.transform, false);
            RectTransform txtRt = txtObj.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;
            Text txt = txtObj.AddComponent<Text>();
            txt.font = font;
            txt.text = label;
            txt.fontSize = fontSize;
            txt.fontStyle = FontStyle.Bold;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;

            return btn;
        }

        private static Button CreateCornerButton(string name, Transform parent, Font font, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color bgColor)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Image img = obj.AddComponent<Image>();
            img.color = bgColor;
            Button btn = obj.AddComponent<Button>();

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(obj.transform, false);
            RectTransform txtRt = txtObj.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;
            Text txt = txtObj.AddComponent<Text>();
            txt.font = font;
            txt.text = label;
            txt.fontSize = 18;
            txt.fontStyle = FontStyle.Bold;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;

            return btn;
        }

        #endregion
    }
}
