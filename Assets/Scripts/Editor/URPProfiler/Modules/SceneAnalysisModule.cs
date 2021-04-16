using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Collections.Generic;
using System.Text;

namespace URPProfiler.Modules
{
    public class SceneAnalysisModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "场景分析与验证";
        public override string ModuleDescription => "渲染层调试和LOD系统调试";
        
        private Vector2 scrollPosition;
        private bool showLayerDebug = true;
        private bool showLODDebug = true;
        private bool showVisibility = true;
        
        private bool visualizeLayers = false;
        private int selectedLayer = 0;
        private bool visualizeLOD = false;
        private LODGroup selectedLODGroup = null;
        
        private List<LODGroup> sceneLODGroups = new List<LODGroup>();
        private List<GameObject> sceneObjects = new List<GameObject>();
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            if (Application.isPlaying)
            {
                // LOD组列表更新
                sceneLODGroups.Clear();
                sceneLODGroups.AddRange(UnityEngine.Object.FindObjectsOfType<LODGroup>());
                
                // 场景物体列表更新
                sceneObjects.Clear();
                GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
                foreach (var root in roots)
                {
                    CollectObjectsRecursive(root, sceneObjects);
                }
            }
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // 渲染层调试
            showLayerDebug = EditorGUILayout.Foldout(showLayerDebug, "渲染层调试");
            if (showLayerDebug)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                visualizeLayers = EditorGUILayout.Toggle("可视化渲染层", visualizeLayers);
                string[] layerNames = new string[32];
                for (int i = 0; i < 32; i++)
                {
                    layerNames[i] = LayerMask.LayerToName(i);
                }
                selectedLayer = EditorGUILayout.MaskField("选择渲染层", selectedLayer, layerNames);
                
                EditorGUILayout.Space();
                
                if (GUILayout.Button("分析渲染层遮挡关系"))
                {
                    AnalyzeLayerOcclusion();
                }
                
                if (GUILayout.Button("运行层筛选测试"))
                {
                    RunLayerFilterTest();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // LOD系统调试
            showLODDebug = EditorGUILayout.Foldout(showLODDebug, "LOD系统调试");
            if (showLODDebug)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                visualizeLOD = EditorGUILayout.Toggle("可视化LOD级别", visualizeLOD);
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("场景LOD组:");
                
                foreach (var lodGroup in sceneLODGroups)
                {
                    if (lodGroup != null)
                    {
                        EditorGUILayout.BeginHorizontal();
                        if (GUILayout.Button(lodGroup.gameObject.name, EditorStyles.label))
                        {
                            selectedLODGroup = lodGroup;
                            Selection.activeObject = lodGroup.gameObject;
                        }
                        EditorGUILayout.LabelField($"LOD级别: {lodGroup.lodCount}", GUILayout.Width(120));
                        EditorGUILayout.EndHorizontal();
                    }
                }
                
                if (sceneLODGroups.Count == 0)
                {
                    EditorGUILayout.HelpBox("场景中没有找到LOD组", MessageType.Info);
                }
                
                // 选中LOD组参数修改
                if (selectedLODGroup != null)
                {
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("选中LOD组参数:", EditorStyles.boldLabel);
                    
                    LOD[] lods = selectedLODGroup.GetLODs();
                    for (int i = 0; i < lods.Length; i++)
                    {
                        EditorGUILayout.LabelField($"LOD {i} 距离: {lods[i].screenRelativeTransitionHeight}");
                    }
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 可见性分析
            showVisibility = EditorGUILayout.Foldout(showVisibility, "可见性分析");
            if (showVisibility)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField("场景物体统计:");
                EditorGUILayout.LabelField($"总物体数量: {sceneObjects.Count}");
                EditorGUILayout.LabelField($"LOD组数量: {sceneLODGroups.Count}");
                
                if (GUILayout.Button("分析可见性"))
                {
                    AnalyzeVisibility();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private void CollectObjectsRecursive(GameObject obj, List<GameObject> collection)
        {
            collection.Add(obj);
            foreach (Transform child in obj.transform)
            {
                CollectObjectsRecursive(child.gameObject, collection);
            }
        }
        
        private void AnalyzeLayerOcclusion()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("渲染层遮挡关系分析:");
            sb.AppendLine($"选中的渲染层: {LayerMask.LayerToName(selectedLayer)}");
            sb.AppendLine($"场景物体数量: {sceneObjects.Count}");
            
            int objectsOnLayer = 0;
            foreach (var obj in sceneObjects)
            {
                if (obj.layer == selectedLayer)
                {
                    objectsOnLayer++;
                }
            }
            
            sb.AppendLine($"该层物体数量: {objectsOnLayer}");
            
            Debug.Log(sb.ToString());
        }
        
        private void RunLayerFilterTest()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("层筛选测试结果:");
            sb.AppendLine($"测试层: {LayerMask.LayerToName(selectedLayer)}");
            sb.AppendLine("\n该层可见物体:");
            
            int visibleCount = 0;
            foreach (var obj in sceneObjects)
            {
                if (obj.layer == selectedLayer && obj.activeInHierarchy)
                {
                    sb.AppendLine($"- {obj.name}");
                    visibleCount++;
                }
            }
            
            sb.AppendLine($"\n可见物体数量: {visibleCount}");
            
            Debug.Log(sb.ToString());
        }
        
        private void AnalyzeVisibility()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("可见性分析:");
            sb.AppendLine($"场景物体总数: {sceneObjects.Count}");
            sb.AppendLine($"LOD组数量: {sceneLODGroups.Count}");
            sb.AppendLine("\nLOD组分析:");
            
            foreach (var lodGroup in sceneLODGroups)
            {
                if (lodGroup != null)
                {
                    LOD[] lods = lodGroup.GetLODs();
                    sb.AppendLine($"- {lodGroup.gameObject.name}: {lods.Length} 个LOD级别");
                }
            }
            
            Debug.Log(sb.ToString());
        }
        
        private void OnSceneGUI(SceneView sceneView)
        {
            if (visualizeLayers)
            {
                // 可视化渲染层
                foreach (var obj in sceneObjects)
                {
                    if (obj.layer == selectedLayer)
                    {
                        Color color = Color.yellow;
                        color.a = 0.3f;
                        Handles.color = color;
                        Bounds bounds = obj.GetComponent<Renderer>()?.bounds ?? new Bounds(obj.transform.position, Vector3.one);
                        Handles.DrawWireCube(bounds.center, bounds.size);
                    }
                }
            }
            
            if (visualizeLOD)
            {
                // 可视化LOD级别
                foreach (var lodGroup in sceneLODGroups)
                {
                    if (lodGroup != null)
                    {
                        Color color = Color.green;
                        color.a = 0.3f;
                        Handles.color = color;
                        
                        // 简化绘制，实际应该绘制LOD切换距离
                        Bounds bounds = lodGroup.GetComponent<Renderer>()?.bounds ?? new Bounds(lodGroup.transform.position, Vector3.one);
                        Handles.DrawWireCube(bounds.center, bounds.size * 1.1f);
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
    }
}
