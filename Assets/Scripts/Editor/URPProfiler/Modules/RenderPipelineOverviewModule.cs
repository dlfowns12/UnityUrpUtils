using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Text;

namespace URPProfiler.Modules
{
    public class RenderPipelineOverviewModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "渲染管线概览";
        public override string ModuleDescription => "实时渲染统计数据和URP资产配置查看";
        
        private Vector2 scrollPosition;
        private bool showStats = true;
        private bool showURPAsset = true;
        private bool showRendererAsset = true;
        private bool showRendererFeatures = true;
        
        private int drawCalls;
        private int batches;
        private int tris;
        private int verts;
        private int lightCount;
        private int shadowCasters;
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            if (Application.isPlaying)
            {
                
                // 光源统计
                lightCount = UnityEngine.Object.FindObjectsOfType<Light>().Length;
                
                // 阴影投射器统计
                shadowCasters = CountShadowCasters();
            }
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // 实时渲染统计数据
            showStats = EditorGUILayout.Foldout(showStats, "实时渲染统计数据");
            if (showStats)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField("绘制调用: " + drawCalls);
                EditorGUILayout.LabelField("批处理: " + batches);
                EditorGUILayout.LabelField("三角形: " + tris);
                EditorGUILayout.LabelField("顶点: " + verts);
                EditorGUILayout.LabelField("光源数量: " + lightCount);
                EditorGUILayout.LabelField("阴影投射器: " + shadowCasters);
                
                // 内存使用情况
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("内存使用情况", EditorStyles.boldLabel);
                
                // 纹理内存
                long textureMemory = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
                EditorGUILayout.LabelField("纹理内存: " + textureMemory + " MB");
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // URP资产配置查看器
            showURPAsset = EditorGUILayout.Foldout(showURPAsset, "URP资产配置查看器");
            if (showURPAsset)
            {
                EditorGUI.indentLevel++;
                
                UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                if (urpAsset != null)
                {
                    EditorGUILayout.BeginVertical(GUI.skin.box);
                    
                    EditorGUILayout.ObjectField("当前URP Asset", urpAsset, typeof(UniversalRenderPipelineAsset), false);
                    
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("基础设置", EditorStyles.boldLabel);
                    EditorGUILayout.LabelField("渲染API: " + urpAsset.mainLightRenderingMode);
                    EditorGUILayout.LabelField("SRP批处理: " + urpAsset.supportsDynamicBatching);
                    EditorGUILayout.LabelField("动态批处理: " + urpAsset.supportsDynamicBatching);
                    
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("质量设置", EditorStyles.boldLabel);
                    EditorGUILayout.LabelField("最大光源数量: " + urpAsset.maxAdditionalLightsCount);
                    EditorGUILayout.LabelField("阴影级联数量: " + urpAsset.shadowCascadeCount);
                    EditorGUILayout.LabelField("阴影距离: " + urpAsset.shadowDistance);
                    
                    EditorGUILayout.EndVertical();
                }
                else
                {
                    EditorGUILayout.HelpBox("当前未使用URP渲染管线", MessageType.Warning);
                }
                
                EditorGUI.indentLevel--;
            }
            
            // Renderer Asset配置查看
            showRendererAsset = EditorGUILayout.Foldout(showRendererAsset, "Renderer Asset配置查看");
            if (showRendererAsset)
            {
                EditorGUI.indentLevel++;
                
                
                EditorGUI.indentLevel--;
            }
            
            // 渲染特征状态监控
            showRendererFeatures = EditorGUILayout.Foldout(showRendererFeatures, "渲染特征状态监控");
            if (showRendererFeatures)
            {
                EditorGUI.indentLevel++;
                
                UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private int CountShadowCasters()
        {
            int count = 0;
            GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (var root in roots)
            {
                count += CountShadowCastersRecursive(root.transform);
            }
            return count;
        }
        
        private int CountShadowCastersRecursive(Transform transform)
        {
            int count = 0;
            
            Renderer renderer = transform.GetComponent<Renderer>();
            if (renderer != null && renderer.shadowCastingMode != ShadowCastingMode.Off)
            {
                count++;
            }
            
            for (int i = 0; i < transform.childCount; i++)
            {
                count += CountShadowCastersRecursive(transform.GetChild(i));
            }
            
            return count;
        }
    }
}
