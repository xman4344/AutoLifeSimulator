#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using AutoLifeSimulator.Vehicle;

namespace AutoLifeSimulator.EditorTools
{
    /// <summary>
    /// Generates a reproducible placeholder vehicle physics scene.
    /// Run from Tools > AutoLifeSimulator > Create Vehicle Physics Test Scene.
    /// </summary>
    public static class VehiclePhysicsTestSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/VehiclePhysicsTest.unity";

        [MenuItem("Tools/AutoLifeSimulator/Create Vehicle Physics Test Scene")]
        public static void Build()
        {
            if (!EditorUtility.DisplayDialog(
                    "Create vehicle physics test scene",
                    "This creates or replaces Assets/Scenes/VehiclePhysicsTest.unity. Continue?",
                    "Create scene", "Cancel"))
                return;

            EnsureFolder("Assets/Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateTrack();
            GameObject vehicle = CreateVehicle();
            CreateLightingAndCamera(vehicle);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Selection.activeGameObject = vehicle;
            Debug.Log("Vehicle physics test scene created at " + ScenePath +
                      ". Review wheel contact and collider alignment before pressing Play.");
        }

        private static GameObject CreateVehicle()
        {
            GameObject root = new GameObject("TestVehicle");
            root.transform.position = new Vector3(0f, 0.8f, 0f);

            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 1400f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.centerOfMass = new Vector3(0f, -0.35f, 0.05f);

            GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chassis.name = "ChassisVisualAndCollider";
            chassis.transform.SetParent(root.transform, false);
            chassis.transform.localPosition = Vector3.zero;
            chassis.transform.localRotation = Quaternion.identity;
            chassis.transform.localScale = new Vector3(1.8f, 0.55f, 4.2f);

            WheelCollider fl = CreateWheelCollider(root.transform, "FrontLeft_WheelCollider", -0.78f, -0.35f, 1.30f);
            WheelCollider fr = CreateWheelCollider(root.transform, "FrontRight_WheelCollider", 0.78f, -0.35f, 1.30f);
            WheelCollider rl = CreateWheelCollider(root.transform, "RearLeft_WheelCollider", -0.78f, -0.35f, -1.30f);
            WheelCollider rr = CreateWheelCollider(root.transform, "RearRight_WheelCollider", 0.78f, -0.35f, -1.30f);

            Transform flVisual = CreateWheelVisual(root.transform, "FrontLeft_WheelVisual", fl.transform.localPosition);
            Transform frVisual = CreateWheelVisual(root.transform, "FrontRight_WheelVisual", fr.transform.localPosition);
            Transform rlVisual = CreateWheelVisual(root.transform, "RearLeft_WheelVisual", rl.transform.localPosition);
            Transform rrVisual = CreateWheelVisual(root.transform, "RearRight_WheelVisual", rr.transform.localPosition);

            VehicleEngineModel engine = root.AddComponent<VehicleEngineModel>();
            VehicleDrivetrainController drivetrain = root.AddComponent<VehicleDrivetrainController>();
            WheelSurfaceGripController grip = root.AddComponent<WheelSurfaceGripController>();
            VehicleStabilityAssist stability = root.AddComponent<VehicleStabilityAssist>();
            VehicleAdvancedAssist advanced = root.AddComponent<VehicleAdvancedAssist>();
            VehicleTestTelemetryLogger telemetry = root.AddComponent<VehicleTestTelemetryLogger>();
            WheelColliderSetup wheelSetup = root.AddComponent<WheelColliderSetup>();
            WheelVisualSynchronizer visualSync = root.AddComponent<WheelVisualSynchronizer>();
            MobileVehicleInput input = root.AddComponent<MobileVehicleInput>();
            VehicleTestKeyboardInput keyboardInput = root.AddComponent<VehicleTestKeyboardInput>();

            SetObjectReferences(drivetrain, new[]
            {
                ("frontLeft", (Object)fl), ("frontRight", fr), ("rearLeft", rl),
                ("rearRight", rr), ("engine", engine)
            });
            SetObjectReferences(grip, new[] { ("wheels", (Object)fl) }, new Object[] { fl, fr, rl, rr });
            SetObjectReferences(wheelSetup, new[] { ("wheels", (Object)fl) }, new Object[] { fl, fr, rl, rr });
            SetObjectReferences(input, new[] { ("vehicle", (Object)drivetrain) });
            SetObjectReferences(keyboardInput, new[] { ("vehicle", (Object)drivetrain) });

            SerializedObject sync = new SerializedObject(visualSync);
            SerializedProperty bindings = sync.FindProperty("wheels");
            bindings.arraySize = 4;
            WheelCollider[] colliders = { fl, fr, rl, rr };
            Transform[] visuals = { flVisual, frVisual, rlVisual, rrVisual };
            for (int i = 0; i < 4; i++)
            {
                SerializedProperty element = bindings.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("collider").objectReferenceValue = colliders[i];
                element.FindPropertyRelative("visual").objectReferenceValue = visuals[i];
            }
            sync.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(root);
            return root;
        }

        private static WheelCollider CreateWheelCollider(Transform parent, string name, float x, float y, float z)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, z);
            WheelCollider wheel = go.AddComponent<WheelCollider>();
            wheel.radius = 0.34f;
            wheel.suspensionDistance = 0.18f;
            JointSpring spring = wheel.suspensionSpring;
            spring.spring = 35000f;
            spring.damper = 4500f;
            spring.targetPosition = 0.5f;
            wheel.suspensionSpring = spring;
            return wheel;
        }

        private static Transform CreateWheelVisual(Transform parent, string name, Vector3 position)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = name;
            wheel.transform.SetParent(parent, false);
            wheel.transform.localPosition = position;
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.34f, 0.12f, 0.34f);
            Collider primitiveCollider = wheel.GetComponent<Collider>();
            if (primitiveCollider != null)
                Object.DestroyImmediate(primitiveCollider);
            return wheel.transform;
        }

        private static void CreateTrack()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "TestTrack_Flat";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(4f, 1f, 4f);

            GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp.name = "HillHold_Ramp";
            ramp.transform.position = new Vector3(0f, 0.35f, 18f);
            ramp.transform.localScale = new Vector3(8f, 0.35f, 12f);
            ramp.transform.rotation = Quaternion.Euler(-7f, 0f, 0f);
        }

        private static void CreateLightingAndCamera(GameObject vehicle)
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject cameraObject = new GameObject("Test Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 60f;
            cameraObject.transform.position = vehicle.transform.position + new Vector3(7f, 5f, -9f);
            cameraObject.transform.LookAt(vehicle.transform.position + Vector3.up * 0.4f);
            cameraObject.AddComponent<AudioListener>();
        }

        private static void SetObjectReferences(Object target, (string name, Object value)[] references,
            Object[] arrayValues = null)
        {
            SerializedObject serialized = new SerializedObject(target);
            foreach (var reference in references)
            {
                // Array properties are populated below; they are not object-reference properties.
                if (arrayValues != null && reference.name == references[0].name)
                    continue;

                SerializedProperty property = serialized.FindProperty(reference.name);
                if (property != null)
                    property.objectReferenceValue = reference.value;
            }

            if (arrayValues != null)
            {
                SerializedProperty array = serialized.FindProperty(references[0].name);
                if (array != null)
                {
                    array.arraySize = arrayValues.Length;
                    for (int i = 0; i < arrayValues.Length; i++)
                        array.GetArrayElementAtIndex(i).objectReferenceValue = arrayValues[i];
                }
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif
