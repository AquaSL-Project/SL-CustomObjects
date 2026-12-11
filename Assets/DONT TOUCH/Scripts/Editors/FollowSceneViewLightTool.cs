using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace DONT_TOUCH.Scripts.Editors
{
    [EditorTool("Follow Scene Camera", typeof(Light))]
    public class FollowSceneViewLightTool : EditorTool
    {
        private GUIContent icon;

        public override GUIContent toolbarIcon
        {
            get
            {
                if (icon == null)
                    icon = new GUIContent("Light", EditorGUIUtility.IconContent("Lighting").image, "Follow Scene View Camera");

                return icon;
            }
        }

        public override void OnActivated()
        {
            EditorApplication.update += FollowCamera;
            FollowCamera();
        }

        public override void OnWillBeDeactivated()
        {
            EditorApplication.update -= FollowCamera;
        }

        private void OnDisable()
        {
            EditorApplication.update -= FollowCamera;
        }

        private void FollowCamera()
        {
            Light selectedLight = target as Light;

            if (selectedLight == null)
                return;

            SceneView sceneView = SceneView.lastActiveSceneView;

            if (sceneView == null || sceneView.camera == null)
                return;

            Transform sceneCamera = sceneView.camera.transform;
            Transform lightTransform = selectedLight.transform;

            if ((lightTransform.position - sceneCamera.position).sqrMagnitude < 0.0000001f &&
                Quaternion.Angle(lightTransform.rotation, sceneCamera.rotation) < 0.01f)
                return;

            Undo.RecordObject(lightTransform, "Follow Scene Camera");

            lightTransform.SetPositionAndRotation(
                sceneCamera.position,
                sceneCamera.rotation
            );
        }
    }
}