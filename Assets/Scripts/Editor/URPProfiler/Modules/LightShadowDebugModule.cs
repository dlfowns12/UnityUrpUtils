using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Collections.Generic;

namespace URPProfiler.Modules
{
    public class LightShadowDebugModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "光源与阴影调试";
        public override string ModuleDescription => "光源可视化和阴影调试工具";
        
        private Vector2 scrollPosition;
        private bool showLightVisualization = true;
        private bool showShadowDebug = true;
        private bool showLightOverlap = true;
        private bool showShadowCascades = true;
        
        private List<Light> sceneLights = new List<Light>();
        private Light selectedLight = null;
        private bool visualizeLightRanges = false;
        private bool visualizeShadowCascades = false;
        
        private float shadowDistance = 100f;
        private int shadowCascadeCount = 2;
        private float shadowCascadeSplit0 = 0.1f;
        private float shadowCascadeSplit1 = 0.33f;
        private float shadowCascadeSplit2 = 0.66f;
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            if (Application.isPlaying)
            {
                // 光源列表更新
                sceneLights.Clear();
                sceneLights.AddRange(UnityEngine.Object.FindObjectsOfType<Light>());
                
                // URP阴影设置
                UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                if (urpAsset != null)
                {
                    shadowDistance = urpAsset.shadowDistance;
                    shadowCascadeCount = urpAsset.shadowCascadeCount;
                    shadowCascadeSplit0 = urpAsset.shadowCascadeSplit[0];
                    shadowCascadeSplit1 = urpAsset.shadowCascadeSplit[1];
                    shadowCascadeSplit2 = urpAsset.shadowCascadeSplit[2];
                }
            }
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // 光源可视化工具
            showLightVisualization = EditorGUILayout.Foldout(showLightVisualization, "光源可视化工具");
            if (showLightVisualization)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                visualizeLightRanges = EditorGUILayout.Toggle("可视化光源范围", visualizeLightRanges);
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("场景光源列表:");
                
                foreach (var light in sceneLights)
                {
                    if (light != null)
                    {
                        EditorGUILayout.BeginHorizontal();
                        if (GUILayout.Button(light.name, EditorStyles.label))
                        {
                            selectedLight = light;
                            Selection.activeObject = light.gameObject;
                        }
                        EditorGUILayout.LabelField(light.type.ToString(), GUILayout.Width(80));
                        EditorGUILayout.LabelField("强度: " + light.intensity.ToString("F2"), GUILayout.Width(100));
                        EditorGUILayout.EndHorizontal();
                    }
                }
                
                EditorGUILayout.EndVertical();
                
                // 选中光源参数修改
                if (selectedLight != null)
                {
                    EditorGUILayout.BeginVertical(GUI.skin.box);
                    EditorGUILayout.LabelField("选中光源参数:", EditorStyles.boldLabel);
                    
                    selectedLight.color = EditorGUILayout.ColorField("颜色", selectedLight.color);
                    selectedLight.intensity = EditorGUILayout.FloatField("强度", selectedLight.intensity);
                    
                    if (selectedLight.type == LightType.Point || selectedLight.type == LightType.Spot)
                    {
                        selectedLight.range = EditorGUILayout.FloatField("范围", selectedLight.range);
                    }
                    
                    if (selectedLight.type == LightType.Spot)
                    {
                        selectedLight.spotAngle = EditorGUILayout.Slider("聚光灯角度", selectedLight.spotAngle, 1f, 179f);
                    }
                    
                    selectedLight.shadows = (LightShadows)EditorGUILayout.EnumPopup("阴影类型", selectedLight.shadows);
                    
                    if (selectedLight.shadows != LightShadows.None)
                    {
                        selectedLight.shadowStrength = EditorGUILayout.Slider("阴影强度", selectedLight.shadowStrength, 0f, 1f);
                    }
                    
                    EditorGUILayout.EndVertical();
                }
                
                EditorGUI.indentLevel--;
            }
            
            // 光源重叠和冲突检测
            showLightOverlap = EditorGUILayout.Foldout(showLightOverlap, "光源重叠和冲突检测");
            if (showLightOverlap)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                int overlappingLights = CountOverlappingLights();
                EditorGUILayout.LabelField("重叠光源数量: " + overlappingLights);
                
                if (GUILayout.Button("检测光源冲突"))
                {
                    List<LightConflict> conflicts = DetectLightConflicts();
                    foreach (var conflict in conflicts)
                    {
                        EditorGUILayout.HelpBox($"光源冲突: {conflict.light1.name} 和 {conflict.light2.name} 在位置 {conflict.overlapPoint}", MessageType.Warning);
                    }
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 阴影调试工具
            showShadowDebug = EditorGUILayout.Foldout(showShadowDebug, "阴影调试工具");
            if (showShadowDebug)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                visualizeShadowCascades = EditorGUILayout.Toggle("可视化阴影级联", visualizeShadowCascades);
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("阴影设置:");
                
                UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                if (urpAsset != null)
                {
                    EditorGUI.BeginChangeCheck();
                    
                    shadowDistance = EditorGUILayout.FloatField("阴影距离", shadowDistance);
                    shadowCascadeCount = EditorGUILayout.IntSlider("级联数量", shadowCascadeCount, 1, 4);
                    
                    if (shadowCascadeCount > 1)
                    {
                        shadowCascadeSplit0 = EditorGUILayout.Slider("级联分割 0", shadowCascadeSplit0, 0f, shadowCascadeSplit1);
                        shadowCascadeSplit1 = EditorGUILayout.Slider("级联分割 1", shadowCascadeSplit1, shadowCascadeSplit0, shadowCascadeSplit2);
                        shadowCascadeSplit2 = EditorGUILayout.Slider("级联分割 2", shadowCascadeSplit2, shadowCascadeSplit1, 1f);
                    }
                    
                    if (EditorGUI.EndChangeCheck())
                    {
                        urpAsset.shadowDistance = shadowDistance;
                        urpAsset.shadowCascadeCount = shadowCascadeCount;
                        urpAsset.shadowCascadeSplit = new Vector3(shadowCascadeSplit0, shadowCascadeSplit1, shadowCascadeSplit2);
                        EditorUtility.SetDirty(urpAsset);
                    }
                }
                
                EditorGUILayout.Space();
                
                // 阴影贴图查看器
                if (GUILayout.Button("查看阴影贴图"))
                {
                    ShowShadowMaps();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 阴影级联可视化
            showShadowCascades = EditorGUILayout.Foldout(showShadowCascades, "阴影级联可视化");
            if (showShadowCascades)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField("级联颜色:");
                EditorGUILayout.LabelField("级联 0: 红色");
                EditorGUILayout.LabelField("级联 1: 绿色");
                EditorGUILayout.LabelField("级联 2: 蓝色");
                EditorGUILayout.LabelField("级联 3: 黄色");
                
                EditorGUILayout.Space();
                
                if (GUILayout.Button("在场景视图中显示级联"))
                {
                    visualizeShadowCascades = true;
                }
                
                if (GUILayout.Button("隐藏级联显示"))
                {
                    visualizeShadowCascades = false;
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private int CountOverlappingLights()
        {
            int count = 0;
            for (int i = 0; i < sceneLights.Count; i++)
            {
                for (int j = i + 1; j < sceneLights.Count; j++)
                {
                    if (DoLightsOverlap(sceneLights[i], sceneLights[j]))
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        
        private bool DoLightsOverlap(Light light1, Light light2)
        {
            if (light1.type == LightType.Directional || light2.type == LightType.Directional)
            {
                return true; // 方向光总是重叠
            }
            
            float distance = Vector3.Distance(light1.transform.position, light2.transform.position);
            float maxRange = 0f;
            
            if (light1.type == LightType.Point)
                maxRange += light1.range;
            else if (light1.type == LightType.Spot)
                maxRange += light1.range;
            
            if (light2.type == LightType.Point)
                maxRange += light2.range;
            else if (light2.type == LightType.Spot)
                maxRange += light2.range;
            
            return distance < maxRange;
        }
        
        private List<LightConflict> DetectLightConflicts()
        {
            List<LightConflict> conflicts = new List<LightConflict>();
            
            for (int i = 0; i < sceneLights.Count; i++)
            {
                for (int j = i + 1; j < sceneLights.Count; j++)
                {
                    if (DoLightsOverlap(sceneLights[i], sceneLights[j]))
                    {
                        Vector3 overlapPoint = (sceneLights[i].transform.position + sceneLights[j].transform.position) * 0.5f;
                        conflicts.Add(new LightConflict(sceneLights[i], sceneLights[j], overlapPoint));
                    }
                }
            }
            
            return conflicts;
        }
        
        private void ShowShadowMaps()
        {
            // 阴影贴图查看器实现
            // 这里可以添加阴影贴图的实时查看功能
            Debug.Log("阴影贴图查看器功能");
        }
        
        private void OnSceneGUI(SceneView sceneView)
        {
            if (visualizeLightRanges)
            {
                foreach (var light in sceneLights)
                {
                    if (light != null)
                    {
                        Color color = light.color;
                        color.a = 0.3f;
                        
                        if (light.type == LightType.Point)
                        {
                            Handles.color = color;
                            Handles.DrawWireDisc(light.transform.position, Vector3.up, light.range);
                            Handles.DrawWireDisc(light.transform.position, Vector3.right, light.range);
                            Handles.DrawWireDisc(light.transform.position, Vector3.forward, light.range);
                        }
                        else if (light.type == LightType.Spot)
                        {
                            Handles.color = color;
                            float angle = light.spotAngle * Mathf.Deg2Rad;
                            float radius = light.range * Mathf.Tan(angle * 0.5f);
                            Vector3 endPos = light.transform.position + light.transform.forward * light.range;
                            Handles.DrawWireDisc(endPos, light.transform.forward, radius);
                            Handles.DrawLine(light.transform.position, endPos + light.transform.right * radius);
                            Handles.DrawLine(light.transform.position, endPos - light.transform.right * radius);
                            Handles.DrawLine(light.transform.position, endPos + light.transform.up * radius);
                            Handles.DrawLine(light.transform.position, endPos - light.transform.up * radius);
                        }
                    }
                }
            }
            
            if (visualizeShadowCascades)
            {
                // 阴影级联可视化
                Camera mainCamera = Camera.main;
                if (mainCamera != null)
                {
                    float[] cascadeDistances = new float[4];
                    cascadeDistances[0] = shadowDistance * shadowCascadeSplit0;
                    cascadeDistances[1] = shadowDistance * shadowCascadeSplit1;
                    cascadeDistances[2] = shadowDistance * shadowCascadeSplit2;
                    cascadeDistances[3] = shadowDistance;
                    
                    Color[] cascadeColors = { Color.red, Color.green, Color.blue, Color.yellow };
                    
                    for (int i = 0; i < shadowCascadeCount; i++)
                    {
                        Handles.color = cascadeColors[i];
                        Handles.color = new Color(Handles.color.r, Handles.color.g, Handles.color.b, 0.3f);
                        
                        float distance = cascadeDistances[i];
                        Vector3 center = mainCamera.transform.position + mainCamera.transform.forward * distance * 0.5f;
                        Vector3 size = new Vector3(distance * 2, distance * 2, distance);
                        
                        Handles.DrawWireCube(center, size);
                    }
                }
            }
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
        
        private struct LightConflict
        {
            public Light light1;
            public Light light2;
            public Vector3 overlapPoint;
            
            public LightConflict(Light l1, Light l2, Vector3 point)
            {
                light1 = l1;
                light2 = l2;
                overlapPoint = point;
            }
        }
    }
}
