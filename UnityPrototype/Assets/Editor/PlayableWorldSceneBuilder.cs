#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AutoLifeSimulator.Vehicle;

namespace AutoLifeSimulator.EditorTools
{
    /// <summary>
    /// Creates a self-contained first playable driving-world scene from primitives.
    /// This is a greybox milestone, not final art or a calibrated vehicle.
    /// </summary>
    public static class PlayableWorldSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/PlayableWorld.unity";
        private static readonly Color Asphalt = new Color(0.12f, 0.14f, 0.16f);
        private static readonly Color Building = new Color(0.48f, 0.51f, 0.54f);

        [MenuItem("Tools/AutoLifeSimulator/Create Playable Driving World")]
        public static void Build()
        {
            if (!EditorUtility.DisplayDialog("Create playable driving world",
                "Create or replace Assets/Scenes/PlayableWorld.unity? This does not alter the Godot project or existing scenes.",
                "Create", "Cancel")) return;

            EnsureFolder("Assets/Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.55f, 0.64f, 0.72f);
            RenderSettings.fogStartDistance = 70f;
            RenderSettings.fogEndDistance = 220f;

            CreateWorld();
            GameObject car = CreateVehicle();
            CreateCamera(car);
            CreateLighting();
            CreateEventSystem();
            CreateMobileHud(car);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Selection.activeGameObject = car;
            Debug.Log("Playable greybox scene created: " + ScenePath +
                      ". Validate wheel contact, UI input, camera modes and performance in Unity before exporting.");
        }

        private static void CreateWorld()
        {
            MakeCube("World_Ground", new Vector3(0f, -0.55f, 35f), new Vector3(180f, 1f, 220f), new Color(0.25f, 0.39f, 0.25f));
            MakeCube("Main_Asphalt_Road", new Vector3(0f, 0.01f, 32f), new Vector3(12f, 0.12f, 190f), Asphalt);
            MakeCube("Cross_Road", new Vector3(0f, 0.02f, 42f), new Vector3(110f, 0.12f, 10f), Asphalt);
            MakeCube("Garage_Approach", new Vector3(0f, 0.025f, -14f), new Vector3(25f, 0.12f, 32f), Asphalt);

            for (int i = -1; i <= 1; i += 2)
            {
                MakeCube("Road_Edge_Line", new Vector3(i * 5.65f, 0.085f, 32f), new Vector3(0.12f, 0.025f, 190f), Color.white);
                MakeCube("Sidewalk", new Vector3(i * 8.2f, 0.12f, 32f), new Vector3(3.0f, 0.25f, 190f), new Color(0.48f, 0.49f, 0.47f));
            }

            for (int z = -45; z <= 115; z += 18)
            {
                MakeCube("Lane_Dash", new Vector3(0f, 0.09f, z), new Vector3(0.16f, 0.025f, 6f), new Color(0.95f, 0.82f, 0.35f));
                CreateStreetLight(new Vector3(-9.8f, 0f, z));
                CreateStreetLight(new Vector3(9.8f, 0f, z + 8f));
            }

            for (int z = -35; z <= 105; z += 28)
            {
                CreateBuilding(new Vector3(-23f, 0f, z), new Vector3(17f, Random.Range(7f, 13f), 18f));
                CreateBuilding(new Vector3(23f, 0f, z + 12f), new Vector3(17f, Random.Range(8f, 15f), 20f));
                CreateTree(new Vector3(-11f, 0f, z + 8f));
                CreateTree(new Vector3(11f, 0f, z - 7f));
            }

            GameObject garage = MakeCube("Player_Garage", new Vector3(0f, 3f, -32f), new Vector3(18f, 6f, 12f), new Color(0.24f, 0.30f, 0.36f));
            MakeCube("Garage_Door", new Vector3(0f, 1.8f, -25.85f), new Vector3(8f, 3.6f, 0.18f), new Color(0.12f, 0.16f, 0.2f));
            MakeCube("Garage_Sign", new Vector3(0f, 5.5f, -25.75f), new Vector3(8f, 0.8f, 0.15f), new Color(0.55f, 0.75f, 0.25f));
            garage.name = "Garage_Exterior_Greybox";
        }

        private static GameObject CreateVehicle()
        {
            GameObject root = new GameObject("PlayerVehicle_Greybox");
            root.transform.position = new Vector3(0f, 0.82f, -7f);
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 1400f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.centerOfMass = new Vector3(0f, -0.35f, 0.05f);

            GameObject body = MakeChildCube(root.transform, "Vehicle_Body", Vector3.zero, new Vector3(1.85f, 0.58f, 4.25f), new Color(0.12f, 0.34f, 0.68f));

            GameObject cabin = MakeChildCube(root.transform, "Vehicle_Cabin", new Vector3(0f, 0.48f, -0.12f), new Vector3(1.48f, 0.62f, 2.05f), new Color(0.16f, 0.25f, 0.32f));
            Collider cabinCollider = cabin.GetComponent<Collider>();
            if (cabinCollider != null) Object.DestroyImmediate(cabinCollider);

            WheelCollider fl = Wheel(root.transform, "Wheel_FL", -0.82f, -0.34f, 1.32f);
            WheelCollider fr = Wheel(root.transform, "Wheel_FR", 0.82f, -0.34f, 1.32f);
            WheelCollider rl = Wheel(root.transform, "Wheel_RL", -0.82f, -0.34f, -1.32f);
            WheelCollider rr = Wheel(root.transform, "Wheel_RR", 0.82f, -0.34f, -1.32f);
            Transform[] visuals =
            {
                WheelVisual(root.transform, "WheelVisual_FL", fl.transform.localPosition),
                WheelVisual(root.transform, "WheelVisual_FR", fr.transform.localPosition),
                WheelVisual(root.transform, "WheelVisual_RL", rl.transform.localPosition),
                WheelVisual(root.transform, "WheelVisual_RR", rr.transform.localPosition)
            };

            VehicleEngineModel engine = root.AddComponent<VehicleEngineModel>();
            VehicleDrivetrainController drive = root.AddComponent<VehicleDrivetrainController>();
            WheelSurfaceGripController grip = root.AddComponent<WheelSurfaceGripController>();
            VehicleStabilityAssist absTcs = root.AddComponent<VehicleStabilityAssist>();
            VehicleAdvancedAssist advanced = root.AddComponent<VehicleAdvancedAssist>();
            WheelColliderSetup wheelSetup = root.AddComponent<WheelColliderSetup>();
            WheelVisualSynchronizer sync = root.AddComponent<WheelVisualSynchronizer>();
            MobileVehicleInput input = root.AddComponent<MobileVehicleInput>();

            Assign(drive, "frontLeft", fl); Assign(drive, "frontRight", fr);
            Assign(drive, "rearLeft", rl); Assign(drive, "rearRight", rr);
            Assign(drive, "engine", engine);
            AssignArray(grip, "wheels", new Object[] { fl, fr, rl, rr });
            AssignArray(wheelSetup, "wheels", new Object[] { fl, fr, rl, rr });
            Assign(input, "vehicle", drive);
#if UNITY_EDITOR
            VehicleTestKeyboardInput keyboard = root.AddComponent<VehicleTestKeyboardInput>();
            Assign(keyboard, "vehicle", drive);
#endif

            SerializedObject s = new SerializedObject(sync);
            SerializedProperty list = s.FindProperty("wheels");
            if (list != null)
            {
                list.arraySize = 4;
                WheelCollider[] wheels = { fl, fr, rl, rr };
                for (int i = 0; i < 4; i++)
                {
                    SerializedProperty item = list.GetArrayElementAtIndex(i);
                    item.FindPropertyRelative("collider").objectReferenceValue = wheels[i];
                    item.FindPropertyRelative("visual").objectReferenceValue = visuals[i];
                }
                s.ApplyModifiedPropertiesWithoutUndo();
            }
            return root;
        }

        private static void CreateCamera(GameObject car)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera cam = cameraObject.AddComponent<Camera>();
            cam.fieldOfView = 68f;
            cameraObject.AddComponent<AudioListener>();
            VehicleCameraRig rig = cameraObject.AddComponent<VehicleCameraRig>();
            Transform anchor = new GameObject("FirstPersonCameraAnchor").transform;
            anchor.SetParent(car.transform, false);
            anchor.localPosition = new Vector3(0f, 0.62f, 0.55f);
            anchor.localRotation = Quaternion.identity;
            Assign(rig, "target", car.transform);
            Assign(rig, "firstPersonAnchor", anchor);
            cameraObject.transform.position = car.transform.position + new Vector3(0f, 4f, -8f);
            cameraObject.transform.LookAt(car.transform.position + Vector3.up);
        }

        private static void CreateMobileHud(GameObject car)
        {
            Canvas canvas = new GameObject("MobileHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            MobileVehicleInput input = car.GetComponent<MobileVehicleInput>();
            VehicleCameraRig cameraRig = Camera.main.GetComponent<VehicleCameraRig>();
            AddLabel(canvas.transform, "AUTOLIFE SIMULATOR  |  DRIVING TEST", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -28f), new Vector2(720f, 54f), 27, TextAnchor.MiddleLeft);
            AddLabel(canvas.transform, "GREYBOX BUILD  •  VEHICLE PHYSICS NOT YET CALIBRATED", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -28f), new Vector2(720f, 50f), 18, TextAnchor.MiddleRight);

            AddHoldButton(canvas.transform, "◀", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(100f, 110f), new Vector2(135f, 135f), input, "SteerLeftDown", "SteerLeftUp");
            AddHoldButton(canvas.transform, "▶", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(245f, 110f), new Vector2(135f, 135f), input, "SteerRightDown", "SteerRightUp");
            AddHoldButton(canvas.transform, "BRAKE", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-300f, 110f), new Vector2(150f, 135f), input, "BrakeDown", "BrakeUp");
            AddHoldButton(canvas.transform, "THROTTLE", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-125f, 110f), new Vector2(160f, 135f), input, "ThrottleDown", "ThrottleUp");
            AddHoldButton(canvas.transform, "HANDBRAKE", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-125f, 265f), new Vector2(160f, 75f), input, "HandbrakeDown", "HandbrakeUp");
            AddClickButton(canvas.transform, "CAMERA", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-115f, -105f), new Vector2(160f, 62f), cameraRig, "NextMode");
            AddClickButton(canvas.transform, "GEAR 1", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-300f, -105f), new Vector2(130f, 62f), input, "SelectFirstGear");
            AddClickButton(canvas.transform, "GEAR 2", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-445f, -105f), new Vector2(130f, 62f), input, "SelectSecondGear");
            AddClickButton(canvas.transform, "REVERSE", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-590f, -105f), new Vector2(130f, 62f), input, "SelectReverse");
            AddLabel(canvas.transform, "Use touch controls • Desktop: WASD / arrows • Camera button cycles views", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(1000f, 42f), 18, TextAnchor.MiddleCenter);
        }

        private static void AddHoldButton(Transform parent, string caption, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, MobileVehicleInput target, string down, string up)
        {
            Button button = MakeButton(parent, caption, anchorMin, anchorMax, position, size);
            EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();
            trigger.triggers = new List<EventTrigger.Entry>();
            AddEvent(trigger, EventTriggerType.PointerDown, target, down);
            AddEvent(trigger, EventTriggerType.PointerUp, target, up);
            AddEvent(trigger, EventTriggerType.PointerExit, target, up);
        }

        private static void AddClickButton(Transform parent, string caption, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, Object target, string method)
        {
            Button button = MakeButton(parent, caption, anchorMin, anchorMax, position, size);
            button.onClick.AddListener(() => { if (target is VehicleCameraRig rig && method == "NextMode") rig.NextMode(); else if (target is MobileVehicleInput input) input.SendMessage(method); });
        }

        private static Button MakeButton(Transform parent, string caption, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            GameObject go = new GameObject("Control_" + caption.Replace(" ", "_"), typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin; rect.anchorMax = anchorMax; rect.anchoredPosition = position; rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.color = new Color(0.08f, 0.13f, 0.19f, 0.82f);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            GameObject label = new GameObject("Label", typeof(RectTransform), typeof(Text));
            label.transform.SetParent(go.transform, false);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero; labelRect.anchorMax = Vector2.one; labelRect.offsetMin = Vector2.zero; labelRect.offsetMax = Vector2.zero;
            Text text = label.GetComponent<Text>();
            text.text = caption; text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 22; text.fontStyle = FontStyle.Bold; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white;
            return button;
        }

        private static void AddEvent(EventTrigger trigger, EventTriggerType type, Object target, string method)
        {
            EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(data => { if (target != null) target.SendMessage(method, SendMessageOptions.DontRequireReceiver); });
            trigger.triggers.Add(entry);
        }

        private static void AddLabel(Transform parent, string value, Vector2 min, Vector2 max, Vector2 pos, Vector2 size, int fontSize, TextAnchor align)
        {
            GameObject go = new GameObject("HUD_Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max; rect.anchoredPosition = pos; rect.sizeDelta = size;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.text = value;
            text.fontSize = fontSize; text.alignment = align; text.color = Color.white;
        }

        private static void CreateEventSystem()
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private static WheelCollider Wheel(Transform parent, string name, float x, float y, float z)
        {
            GameObject go = new GameObject(name); go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, z);
            WheelCollider wheel = go.AddComponent<WheelCollider>();
            wheel.radius = 0.34f; wheel.suspensionDistance = 0.18f;
            JointSpring spring = wheel.suspensionSpring; spring.spring = 35000f; spring.damper = 4500f; spring.targetPosition = 0.5f; wheel.suspensionSpring = spring;
            return wheel;
        }

        private static Transform WheelVisual(Transform parent, string name, Vector3 position)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name; go.transform.SetParent(parent, false); go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, 90f); go.transform.localScale = new Vector3(0.34f, 0.13f, 0.34f);
            Collider collider = go.GetComponent<Collider>(); if (collider != null) Object.DestroyImmediate(collider);
            return go.transform;
        }

        private static GameObject MakeCube(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.position = position; go.transform.localScale = scale;
            Renderer renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = color };
            return go;
        }

        private static GameObject MakeChildCube(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = MakeCube(name, position, scale, color);
            go.transform.SetParent(parent, false); go.transform.localPosition = position; go.transform.localScale = scale;
            return go;
        }

        private static void CreateBuilding(Vector3 position, Vector3 size)
        {
            GameObject building = MakeCube("City_Building_Greybox", position + Vector3.up * size.y * 0.5f, size, Building);
            MakeCube("Building_Window_Band", position + new Vector3(0f, size.y * 0.62f, -size.z * 0.501f), new Vector3(size.x * 0.72f, 1.1f, 0.08f), new Color(0.16f, 0.25f, 0.32f));
            building.isStatic = true;
        }

        private static void CreateTree(Vector3 position)
        {
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Tree_Trunk"; trunk.transform.position = position + Vector3.up; trunk.transform.localScale = new Vector3(0.45f, 1f, 0.45f);
            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Tree_Crown"; crown.transform.position = position + Vector3.up * 3f; crown.transform.localScale = Vector3.one * 3f;
            crown.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = new Color(0.12f, 0.35f, 0.18f) };
        }

        private static void CreateStreetLight(Vector3 position)
        {
            GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Street_Light_Pole"; pole.transform.position = position + Vector3.up * 3f; pole.transform.localScale = new Vector3(0.12f, 3f, 0.12f);
            GameObject arm = MakeCube("Street_Light_Arm", position + new Vector3(0f, 5.9f, 0.65f), new Vector3(0.12f, 0.12f, 1.3f), Color.gray);
            GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lamp.name = "Street_Light"; lamp.transform.position = position + new Vector3(0f, 5.8f, 1.2f); lamp.transform.localScale = Vector3.one * 0.3f;
            Light light = lamp.AddComponent<Light>(); light.type = LightType.Point; light.range = 10f; light.intensity = 0.7f;
        }

        private static void CreateLighting()
        {
            GameObject sun = new GameObject("Sun");
            Light light = sun.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
        }

        private static void Assign(Object target, string field, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);
            if (property != null) { property.objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target); }
            else Debug.LogWarning("Field not found: " + field + " on " + target.GetType().Name);
        }

        private static void AssignArray(Object target, string field, Object[] values)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(field);
            if (property != null)
            {
                property.arraySize = values.Length;
                for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
                so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string[] parts = path.Split('/'); string current = parts[0];
            for (int i = 1; i < parts.Length; i++) { string next = current + "/" + parts[i]; if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]); current = next; }
        }
    }
}
#endif
