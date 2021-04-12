using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Collections.Generic;
using System.Text;

namespace URPProfiler.Modules
{
    public class MaterialShaderAnalysisModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "材质与着色器分析";
        public override string ModuleDescription => "材质实例浏览器和着色器调试视图";
        
        private Vector2 scrollPosition;
        private bool showMaterialBrowser = true;
        private bool showShaderDebug = true;
        private bool showShaderVariants = true;
        private bool showMaterialProperties = true;
        
        private List<Material> sceneMaterials = new List<Material>();
        private Material selectedMaterial = null;
        private ShaderDebugView debugView = ShaderDebugView.None;
        
        private int materialCount;
        private int shaderVariantCount;
        private int totalMaterialMemory;
        
        public enum ShaderDebugView
        {
            None,
            Normals,
            Tangents,
            Bitangents,
            UVs,
            Depth,
            WorldPosition,
            ViewPosition
        }
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            if (Application.isPlaying)
            {
                // 材质列表更新
                sceneMaterials.Clear();
                
                // 收集场景中所有材质
                Renderer[] renderers = UnityEngine.Object.FindObjectsOfType<Renderer>();
                HashSet<Material> materialSet = new HashSet<Material>();
                
                foreach (var renderer in renderers)
                {
                    if (renderer != null && renderer.sharedMaterials != null)
                    {
                        foreach (var material in renderer.sharedMaterials)
                        {
                            if (material != null && !materialSet.Contains(material))
                            {
                                materialSet.Add(material);
                                sceneMaterials.Add(material);
                            }
                        }
                    }
                }
                
                materialCount = sceneMaterials.Count;
                shaderVariantCount = CountShaderVariants();
                totalMaterialMemory = EstimateMaterialMemory();
            }
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // 材质实例浏览器
            showMaterialBrowser = EditorGUILayout.Foldout(showMaterialBrowser, "材质实例浏览器");
            if (showMaterialBrowser)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField($"场景材质数量: {materialCount}");
                EditorGUILayout.LabelField($"着色器变体数量: {shaderVariantCount}");
                EditorGUILayout.LabelField($"估计材质内存: {totalMaterialMemory / 1024} KB");
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("场景材质列表:");
                
                foreach (var material in sceneMaterials)
                {
                    if (material != null)
                    {
                        EditorGUILayout.BeginHorizontal();
                        if (GUILayout.Button(material.name, EditorStyles.label))
                        {
                            selectedMaterial = material;
                            Selection.activeObject = material;
                        }
                        EditorGUILayout.LabelField(material.shader.name, GUILayout.Width(200));
                        EditorGUILayout.EndHorizontal();
                    }
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 材质属性实时修改
            showMaterialProperties = EditorGUILayout.Foldout(showMaterialProperties, "材质属性实时修改");
            if (showMaterialProperties && selectedMaterial != null)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField("选中材质属性:", EditorStyles.boldLabel);
                
                // 显示材质属性
                SerializedObject serializedMaterial = new SerializedObject(selectedMaterial);
                SerializedProperty iterator = serializedMaterial.GetIterator();
                
                bool enterChildren = true;
                while (iterator.NextVisible(enterChildren))
                {
                    if (iterator.name == "m_Name")
                        continue;
                    
                    EditorGUILayout.PropertyField(iterator, true);
                    enterChildren = false;
                }
                
                if (serializedMaterial.hasModifiedProperties)
                {
                    serializedMaterial.ApplyModifiedProperties();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 着色器变体统计
            showShaderVariants = EditorGUILayout.Foldout(showShaderVariants, "着色器变体统计");
            if (showShaderVariants)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                if (GUILayout.Button("分析着色器变体"))
                {
                    AnalyzeShaderVariants();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 着色器调试视图
            showShaderDebug = EditorGUILayout.Foldout(showShaderDebug, "着色器调试视图");
            if (showShaderDebug)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField("调试视图:");
                debugView = (ShaderDebugView)EditorGUILayout.EnumPopup(debugView);
                
                if (debugView != ShaderDebugView.None)
                {
                    if (GUILayout.Button("启用调试视图"))
                    {
                        EnableShaderDebugView(debugView);
                    }
                }
                
                if (GUILayout.Button("禁用调试视图"))
                {
                    DisableShaderDebugView();
                }
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("调试视图说明:");
                EditorGUILayout.LabelField("- 法线: 显示法线方向");
                EditorGUILayout.LabelField("- 切线: 显示切线方向");
                EditorGUILayout.LabelField("- 双切线: 显示双切线方向");
                EditorGUILayout.LabelField("- UVs: 显示UV坐标");
                EditorGUILayout.LabelField("- 深度: 显示深度值");
                EditorGUILayout.LabelField("- 世界位置: 显示世界空间位置");
                EditorGUILayout.LabelField("- 视图位置: 显示视图空间位置");
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private int CountShaderVariants()
        {
            int count = 0;
            HashSet<Shader> shaderSet = new HashSet<Shader>();
            
            foreach (var material in sceneMaterials)
            {
                if (material != null && material.shader != null && !shaderSet.Contains(material.shader))
                {
                    shaderSet.Add(material.shader);
                    // 估算着色器变体数量
                    count += 10; // 简化估算
                }
            }
            
            return count;
        }
        
        private int EstimateMaterialMemory()
        {
            int memory = 0;
            
            foreach (var material in sceneMaterials)
            {
                if (material != null)
                {
                    // 估算每个材质的内存占用
                    memory += 1024; // 简化估算
                }
            }
            
            return memory;
        }
        
        private void AnalyzeShaderVariants()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("着色器变体分析:");
            sb.AppendLine($"场景材质数量: {materialCount}");
            sb.AppendLine($"估算着色器变体数量: {shaderVariantCount}");
            
            HashSet<Shader> shaderSet = new HashSet<Shader>();
            foreach (var material in sceneMaterials)
            {
                if (material != null && material.shader != null && !shaderSet.Contains(material.shader))
                {
                    shaderSet.Add(material.shader);
                    sb.AppendLine($"- {material.shader.name}");
                }
            }
            
            Debug.Log(sb.ToString());
        }
        
        private void EnableShaderDebugView(ShaderDebugView view)
        {
            // 这里可以实现着色器调试视图的启用
            // 实际实现需要创建自定义着色器和替换材质
            Debug.Log($"启用调试视图: {view}");
        }
        
        private void DisableShaderDebugView()
        {
            // 这里可以实现着色器调试视图的禁用
            Debug.Log("禁用调试视图");
        }
        
        public override void OnEnable()
        {
            base.OnEnable();
        }
        
        public override void OnDisable()
        {
            base.OnDisable();
            DisableShaderDebugView();
        }
    }
}
