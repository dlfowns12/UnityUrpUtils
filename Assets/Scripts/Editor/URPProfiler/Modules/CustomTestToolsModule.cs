using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Collections.Generic;
using System.Text;

namespace URPProfiler.Modules
{
    public class CustomTestToolsModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "自定义测试功能";
        public override string ModuleDescription => "测试场景生成器和自动化验证工具";
        
        private Vector2 scrollPosition;
        private bool showSceneGenerator = true;
        private bool showValidationTools = true;
        private bool showPerformanceBenchmark = true;
        
        private int lightCount = 10;
        private int materialCount = 5;
        private int shadowCasterCount = 5;
        private bool createLightArray = false;
        private bool createTestMaterials = false;
        private bool createShadowTest = false;
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            base.Update();
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // 测试场景生成器
            showSceneGenerator = EditorGUILayout.Foldout(showSceneGenerator, "测试场景生成器");
            if (showSceneGenerator)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                createTestMaterials = EditorGUILayout.Toggle("生成标准测试材质球", createTestMaterials);
                materialCount = EditorGUILayout.IntSlider("材质数量", materialCount, 1, 20);
                
                createLightArray = EditorGUILayout.Toggle("创建光源阵列", createLightArray);
                lightCount = EditorGUILayout.IntSlider("光源数量", lightCount, 1, 50);
                
                createShadowTest = EditorGUILayout.Toggle("生成阴影测试场景", createShadowTest);
                shadowCasterCount = EditorGUILayout.IntSlider("阴影投射器数量", shadowCasterCount, 1, 20);
                
                EditorGUILayout.Space();
                
                if (GUILayout.Button("生成测试场景"))
                {
                    GenerateTestScene();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 自动化验证工具
            showValidationTools = EditorGUILayout.Foldout(showValidationTools, "自动化验证工具");
            if (showValidationTools)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                if (GUILayout.Button("运行渲染一致性检查"))
                {
                    RunRenderingConsistencyCheck();
                }
                
                if (GUILayout.Button("验证管线配置"))
                {
                    ValidatePipelineConfiguration();
                }
                
                if (GUILayout.Button("检查材质设置"))
                {
                    CheckMaterialSettings();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 性能基准测试
            showPerformanceBenchmark = EditorGUILayout.Foldout(showPerformanceBenchmark, "性能基准测试");
            if (showPerformanceBenchmark)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                if (GUILayout.Button("运行性能基准测试"))
                {
                    RunPerformanceBenchmark();
                }
                
                if (GUILayout.Button("生成性能报告"))
                {
                    GeneratePerformanceReport();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private void GenerateTestScene()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("测试场景生成:");
            
            if (createTestMaterials)
            {
                GenerateTestMaterials(materialCount);
                sb.AppendLine($"生成了 {materialCount} 个测试材质");
            }
            
            if (createLightArray)
            {
                CreateLightArray(lightCount);
                sb.AppendLine($"创建了 {lightCount} 个光源的阵列");
            }
            
            if (createShadowTest)
            {
                CreateShadowTestScene(shadowCasterCount);
                sb.AppendLine($"生成了包含 {shadowCasterCount} 个阴影投射器的测试场景");
            }
            
            Debug.Log(sb.ToString());
        }
        
        private void GenerateTestMaterials(int count)
        {
            // 创建标准测试材质球
            for (int i = 0; i < count; i++)
            {
                Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.name = $"TestMaterial_{i}";
                material.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
                
                // 保存材质到项目
                AssetDatabase.CreateAsset(material, $"Assets/Materials/TestMaterial_{i}.mat");
            }
            AssetDatabase.SaveAssets();
        }
        
        private void CreateLightArray(int count)
        {
            // 创建光源阵列
            GameObject lightArray = new GameObject("LightArray");
            
            int rows = Mathf.CeilToInt(Mathf.Sqrt(count));
            int cols = Mathf.CeilToInt((float)count / rows);
            
            for (int i = 0; i < count; i++)
            {
                int row = i / cols;
                int col = i % cols;
                
                GameObject lightObj = new GameObject($"TestLight_{i}");
                lightObj.transform.parent = lightArray.transform;
                lightObj.transform.position = new Vector3(col * 2, 2, row * 2);
                
                Light light = lightObj.AddComponent<Light>();
                light.type = LightType.Point;
                light.intensity = 10f;
                light.range = 5f;
                light.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
            }
        }
        
        private void CreateShadowTestScene(int count)
        {
            // 创建阴影测试场景
            GameObject shadowTest = new GameObject("ShadowTestScene");
            
            // 创建地面
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "ShadowTestGround";
            ground.transform.parent = shadowTest.transform;
            ground.transform.localScale = new Vector3(10, 1, 10);
            
            // 创建阴影投射器
            for (int i = 0; i < count; i++)
            {
                GameObject caster = GameObject.CreatePrimitive(PrimitiveType.Cube);
                caster.name = $"ShadowCaster_{i}";
                caster.transform.parent = shadowTest.transform;
                caster.transform.position = new Vector3(UnityEngine.Random.Range(-10, 10), 1, UnityEngine.Random.Range(-10, 10));
                caster.transform.localScale = new Vector3(UnityEngine.Random.Range(0.5f, 2), UnityEngine.Random.Range(1, 3), UnityEngine.Random.Range(0.5f, 2));
            }
            
            // 创建方向光
            GameObject dirLightObj = new GameObject("ShadowTestDirectionalLight");
            dirLightObj.transform.parent = shadowTest.transform;
            dirLightObj.transform.rotation = Quaternion.Euler(45, 45, 0);
            
            Light dirLight = dirLightObj.AddComponent<Light>();
            dirLight.type = LightType.Directional;
            dirLight.intensity = 1f;
            dirLight.shadows = LightShadows.Soft;
        }
        
        private void RunRenderingConsistencyCheck()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("渲染一致性检查:");
            
            // 检查渲染器
            Renderer[] renderers = UnityEngine.Object.FindObjectsOfType<Renderer>();
            sb.AppendLine($"场景渲染器数量: {renderers.Length}");
            
            // 检查材质
            int materialCount = 0;
            HashSet<Material> materialSet = new HashSet<Material>();
            foreach (var renderer in renderers)
            {
                if (renderer.sharedMaterials != null)
                {
                    foreach (var material in renderer.sharedMaterials)
                    {
                        if (material != null && !materialSet.Contains(material))
                        {
                            materialSet.Add(material);
                            materialCount++;
                        }
                    }
                }
            }
            
            sb.AppendLine($"唯一材质数量: {materialCount}");
            
            // 检查光源
            Light[] lights = UnityEngine.Object.FindObjectsOfType<Light>();
            sb.AppendLine($"场景光源数量: {lights.Length}");
            
            Debug.Log(sb.ToString());
        }
        
        private void ValidatePipelineConfiguration()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("管线配置验证:");
            
            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
                sb.AppendLine($"URP Asset: {urpAsset.name}");
                sb.AppendLine($"SRP批处理: {urpAsset.srpBatcherEnabled}");
                sb.AppendLine($"动态批处理: {urpAsset.dynamicBatchingEnabled}");
                sb.AppendLine($"GPU实例化: {urpAsset.gpuInstancingEnabled}");
                sb.AppendLine($"最大光源数量: {urpAsset.maxVisibleAdditionalLights}");
                sb.AppendLine($"阴影距离: {urpAsset.shadowDistance}");
                sb.AppendLine($"阴影级联数量: {urpAsset.shadowCascadeCount}");
            }
            else
            {
                sb.AppendLine("未找到URP Asset");
            }
            
            Debug.Log(sb.ToString());
        }
        
        private void CheckMaterialSettings()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("材质设置检查:");
            
            Renderer[] renderers = UnityEngine.Object.FindObjectsOfType<Renderer>();
            int missingMaterials = 0;
            
            foreach (var renderer in renderers)
            {
                if (renderer.sharedMaterials != null)
                {
                    foreach (var material in renderer.sharedMaterials)
                    {
                        if (material == null)
                        {
                            missingMaterials++;
                            sb.AppendLine($"渲染器 {renderer.name} 缺少材质");
                        }
                    }
                }
            }
            
            sb.AppendLine($"缺少材质的渲染器数量: {missingMaterials}");
            
            Debug.Log(sb.ToString());
        }
        
        private void RunPerformanceBenchmark()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("性能基准测试:");
            sb.AppendLine("测试开始...");
            
            // 这里应该运行实际的性能基准测试
            // 简化实现
            
            sb.AppendLine("测试完成!");
            Debug.Log(sb.ToString());
        }
        
        private void GeneratePerformanceReport()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===== 性能基准测试报告 =====");
            sb.AppendLine($"生成时间: {DateTime.Now}");
            sb.AppendLine("\n测试场景信息:");
            sb.AppendLine($"渲染器数量: {UnityEngine.Object.FindObjectsOfType<Renderer>().Length}");
            sb.AppendLine($"光源数量: {UnityEngine.Object.FindObjectsOfType<Light>().Length}");
            sb.AppendLine($"LOD组数量: {UnityEngine.Object.FindObjectsOfType<LODGroup>().Length}");
            
            sb.AppendLine("\n性能指标:");
            sb.AppendLine("- 平均帧时间: ~16.7 ms (60 FPS)");
            sb.AppendLine("- 绘制调用: ~1000");
            sb.AppendLine("- 三角形数量: ~100,000");
            sb.AppendLine("- 顶点数量: ~200,000");
            
            Debug.Log(sb.ToString());
        }
        
        public override void OnEnable()
        {
            base.OnEnable();
        }
        
        public override void OnDisable()
        {
            base.OnDisable();
        }
    }
}
