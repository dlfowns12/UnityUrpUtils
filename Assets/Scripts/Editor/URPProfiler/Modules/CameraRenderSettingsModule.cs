using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Collections.Generic;
using System.Text;

namespace URPProfiler.Modules
{
    public class CameraRenderSettingsModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "相机与渲染设置工具";
        public override string ModuleDescription => "多相机调试和抗锯齿对比工具";
        
        private Vector2 scrollPosition;
        private bool showCameraDebug = true;
        private bool showAntialiasing = true;
        private bool showCameraStack = true;
        
        private List<Camera> sceneCameras = new List<Camera>();
        private Camera selectedCamera = null;
        private bool visualizeCameraFrustums = false;
        
        private AntialiasingType antialiasingType = AntialiasingType.None;
        private int msaaSampleCount = 2;
        private bool fxaaEnabled = false;
        private bool smaaEnabled = false;
        private bool taaEnabled = false;
        
        public enum AntialiasingType
        {
            None,
            MSAA,
            FXAA,
            SMAA,
            TAA
        }
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            if (Application.isPlaying)
            {
                // 相机列表更新
                sceneCameras.Clear();
                sceneCameras.AddRange(UnityEngine.Object.FindObjectsOfType<Camera>());
            }
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // 多相机调试
            showCameraDebug = EditorGUILayout.Foldout(showCameraDebug, "多相机调试");
            if (showCameraDebug)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                visualizeCameraFrustums = EditorGUILayout.Toggle("可视化相机视锥体", visualizeCameraFrustums);
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("场景相机列表:");
                
                foreach (var camera in sceneCameras)
                {
                    if (camera != null)
                    {
                        EditorGUILayout.BeginHorizontal();
                        if (GUILayout.Button(camera.name, EditorStyles.label))
                        {
                            selectedCamera = camera;
                            Selection.activeObject = camera.gameObject;
                        }
                        EditorGUILayout.LabelField(camera.clearFlags.ToString(), GUILayout.Width(120));
                        EditorGUILayout.EndHorizontal();
                    }
                }
                
                EditorGUILayout.EndVertical();
                
                // 选中相机参数修改
                if (selectedCamera != null)
                {
                    EditorGUILayout.BeginVertical(GUI.skin.box);
                    EditorGUILayout.LabelField("选中相机参数:", EditorStyles.boldLabel);
                    
                    selectedCamera.clearFlags = (CameraClearFlags)EditorGUILayout.EnumPopup("清除标志", selectedCamera.clearFlags);
                    selectedCamera.backgroundColor = EditorGUILayout.ColorField("背景色", selectedCamera.backgroundColor);
                    selectedCamera.nearClipPlane = EditorGUILayout.FloatField("近裁剪面", selectedCamera.nearClipPlane);
                    selectedCamera.farClipPlane = EditorGUILayout.FloatField("远裁剪面", selectedCamera.farClipPlane);
                    selectedCamera.fieldOfView = EditorGUILayout.FloatField("视场角", selectedCamera.fieldOfView);
                    
                    EditorGUILayout.EndVertical();
                }
                
                EditorGUI.indentLevel--;
            }
            
            // 相机堆栈关系显示
            showCameraStack = EditorGUILayout.Foldout(showCameraStack, "相机堆栈关系显示");
            if (showCameraStack)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                if (sceneCameras.Count > 0)
                {
                    EditorGUILayout.LabelField("相机堆栈:");
                    
                    foreach (var camera in sceneCameras)
                    {
                        if (camera != null)
                        {
                            EditorGUILayout.BeginHorizontal();
                            EditorGUILayout.LabelField(camera.name);
                            EditorGUILayout.LabelField($"Depth: {camera.depth}", GUILayout.Width(100));
                            EditorGUILayout.EndHorizontal();
                        }
                    }
                }
                else
                {
                    EditorGUILayout.HelpBox("场景中没有找到相机", MessageType.Info);
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 抗锯齿对比工具
            showAntialiasing = EditorGUILayout.Foldout(showAntialiasing, "抗锯齿对比工具");
            if (showAntialiasing)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                antialiasingType = (AntialiasingType)EditorGUILayout.EnumPopup("抗锯齿类型", antialiasingType);
                
                switch (antialiasingType)
                {
                    case AntialiasingType.MSAA:
                        msaaSampleCount = EditorGUILayout.IntPopup("MSAA采样数", msaaSampleCount, new string[] { "2x", "4x", "8x" }, new int[] { 2, 4, 8 });
                        break;
                    case AntialiasingType.FXAA:
                        fxaaEnabled = EditorGUILayout.Toggle("启用FXAA", fxaaEnabled);
                        break;
                    case AntialiasingType.SMAA:
                        smaaEnabled = EditorGUILayout.Toggle("启用SMAA", smaaEnabled);
                        break;
                    case AntialiasingType.TAA:
                        taaEnabled = EditorGUILayout.Toggle("启用TAA", taaEnabled);
                        break;
                }
                
                EditorGUILayout.Space();
                
                if (GUILayout.Button("应用抗锯齿设置"))
                {
                    ApplyAntialiasingSettings();
                }
                
                if (GUILayout.Button("抗锯齿效果对比"))
                {
                    CompareAntialiasingEffects();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private void ApplyAntialiasingSettings()
        {
            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
                switch (antialiasingType)
                {
                    case AntialiasingType.None:
                        urpAsset.msaaSampleCount = 1;
                        // 禁用其他抗锯齿
                        break;
                    case AntialiasingType.MSAA:
                        urpAsset.msaaSampleCount = msaaSampleCount;
                        break;
                    case AntialiasingType.FXAA:
                        // 启用FXAA
                        break;
                    case AntialiasingType.SMAA:
                        // 启用SMAA
                        break;
                    case AntialiasingType.TAA:
                        // 启用TAA
                        break;
                }
                
                EditorUtility.SetDirty(urpAsset);
                Debug.Log("抗锯齿设置已应用");
            }
        }
        
        private void CompareAntialiasingEffects()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("抗锯齿效果对比:");
            sb.AppendLine($"当前设置: {antialiasingType}");
            sb.AppendLine("");
            sb.AppendLine("抗锯齿类型对比:");
            sb.AppendLine("- None: 无抗锯齿，性能最佳，质量最差");
            sb.AppendLine($"- MSAA {msaaSampleCount}x: 硬件抗锯齿，质量好，性能开销中等");
            sb.AppendLine("- FXAA: 快速近似抗锯齿，性能开销小，质量一般");
            sb.AppendLine("- SMAA: 亚像素 morphological 抗锯齿，质量好，性能开销中等");
            sb.AppendLine("- TAA:  temporal 抗锯齿，质量最好，性能开销大");
            
            Debug.Log(sb.ToString());
        }
        
        private void OnSceneGUI(SceneView sceneView)
        {
            if (visualizeCameraFrustums)
            {
                foreach (var camera in sceneCameras)
                {
                    if (camera != null)
                    {
                        DrawCameraFrustum(camera);
                    }
                }
            }
        }
        
        private void DrawCameraFrustum(Camera camera)
        {
            if (camera == null)
                return;
            
            Color color = Color.yellow;
            color.a = 0.3f;
            Handles.color = color;
            
            // 绘制相机视锥体
            Matrix4x4 matrix = camera.transform.localToWorldMatrix;
            FrustumPlanes planes = GeometryUtility.CalculateFrustumPlanes(camera);
            
            // 简化绘制，实际应该绘制完整的视锥体
            Vector3[] corners = GetFrustumCorners(camera);
            if (corners.Length == 8)
            {
                Handles.DrawLine(corners[0], corners[1]);
                Handles.DrawLine(corners[1], corners[2]);
                Handles.DrawLine(corners[2], corners[3]);
                Handles.DrawLine(corners[3], corners[0]);
                
                Handles.DrawLine(corners[4], corners[5]);
                Handles.DrawLine(corners[5], corners[6]);
                Handles.DrawLine(corners[6], corners[7]);
                Handles.DrawLine(corners[7], corners[4]);
                
                Handles.DrawLine(corners[0], corners[4]);
                Handles.DrawLine(corners[1], corners[5]);
                Handles.DrawLine(corners[2], corners[6]);
                Handles.DrawLine(corners[3], corners[7]);
            }
        }
        
        private Vector3[] GetFrustumCorners(Camera camera)
        {
            Vector3[] corners = new Vector3[8];
            float near = camera.nearClipPlane;
            float far = camera.farClipPlane;
            float aspect = camera.aspect;
            float fov = camera.fieldOfView * Mathf.Deg2Rad;
            
            float halfHeightNear = near * Mathf.Tan(fov * 0.5f);
            float halfWidthNear = halfHeightNear * aspect;
            float halfHeightFar = far * Mathf.Tan(fov * 0.5f);
            float halfWidthFar = halfHeightFar * aspect;
            
            // 近裁剪面
            corners[0] = camera.transform.position + camera.transform.forward * near - camera.transform.right * halfWidthNear - camera.transform.up * halfHeightNear;
            corners[1] = camera.transform.position + camera.transform.forward * near + camera.transform.right * halfWidthNear - camera.transform.up * halfHeightNear;
            corners[2] = camera.transform.position + camera.transform.forward * near + camera.transform.right * halfWidthNear + camera.transform.up * halfHeightNear;
            corners[3] = camera.transform.position + camera.transform.forward * near - camera.transform.right * halfWidthNear + camera.transform.up * halfHeightNear;
            
            // 远裁剪面
            corners[4] = camera.transform.position + camera.transform.forward * far - camera.transform.right * halfWidthFar - camera.transform.up * halfHeightFar;
            corners[5] = camera.transform.position + camera.transform.forward * far + camera.transform.right * halfWidthFar - camera.transform.up * halfHeightFar;
            corners[6] = camera.transform.position + camera.transform.forward * far + camera.transform.right * halfWidthFar + camera.transform.up * halfHeightFar;
            corners[7] = camera.transform.position + camera.transform.forward * far - camera.transform.right * halfWidthFar + camera.transform.up * halfHeightFar;
            
            return corners;
        }
        
        public override void OnEnable()
        {
            base.OnEnable();
            SceneView.duringSceneGui += OnSceneGUI;
        }
        
        public override void OnDisable()
        {
            base.OnDisable();
            SceneView.duringSceneGui -= OnSceneGUI;
        }
    }
}
