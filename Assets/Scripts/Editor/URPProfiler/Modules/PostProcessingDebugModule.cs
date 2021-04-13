using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.PostProcessing;
using System;
using System.Collections.Generic;
using System.Text;

namespace URPProfiler.Modules
{
    public class PostProcessingDebugModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "后期处理效果调试";
        public override string ModuleDescription => "Volume系统调试和后期效果隔离工具";
        
        private Vector2 scrollPosition;
        private bool showVolumeDebug = true;
        private bool showEffectIsolation = true;
        private bool showABTest = true;
        
        private List<Volume> sceneVolumes = new List<Volume>();
        private Volume selectedVolume = null;
        private bool visualizeVolumeWeights = false;
        
        private List<PostProcessEffectSettings> availableEffects = new List<PostProcessEffectSettings>();
        private PostProcessEffectSettings selectedEffect = null;
        
        private bool abTestMode = false;
        private bool abTestState = false;
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            if (Application.isPlaying)
            {
                // Volume列表更新
                sceneVolumes.Clear();
                sceneVolumes.AddRange(UnityEngine.Object.FindObjectsOfType<Volume>());
                
                // 收集可用的后期效果
                availableEffects.Clear();
                // 这里可以通过反射或其他方式收集所有可用的后期效果
            }
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // Volume系统调试
            showVolumeDebug = EditorGUILayout.Foldout(showVolumeDebug, "Volume系统调试");
            if (showVolumeDebug)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                visualizeVolumeWeights = EditorGUILayout.Toggle("可视化Volume权重", visualizeVolumeWeights);
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("当前生效的Volume堆栈:");
                
                foreach (var volume in sceneVolumes)
                {
                    if (volume != null)
                    {
                        EditorGUILayout.BeginHorizontal();
                        if (GUILayout.Button(volume.name, EditorStyles.label))
                        {
                            selectedVolume = volume;
                            Selection.activeObject = volume.gameObject;
                        }
                        EditorGUILayout.LabelField($"优先级: {volume.priority}", GUILayout.Width(100));
                        EditorGUILayout.LabelField($"权重: {volume.weight}", GUILayout.Width(100));
                        EditorGUILayout.EndHorizontal();
                    }
                }
                
                EditorGUILayout.Space();
                
                if (GUILayout.Button("检测Volume冲突"))
                {
                    DetectVolumeConflicts();
                }
                
                EditorGUILayout.EndVertical();
                
                // 选中Volume参数修改
                if (selectedVolume != null)
                {
                    EditorGUILayout.BeginVertical(GUI.skin.box);
                    EditorGUILayout.LabelField("选中Volume参数:", EditorStyles.boldLabel);
                    
                    selectedVolume.priority = EditorGUILayout.FloatField("优先级", selectedVolume.priority);
                    selectedVolume.weight = EditorGUILayout.Slider("权重", selectedVolume.weight, 0f, 1f);
                    selectedVolume.isGlobal = EditorGUILayout.Toggle("全局", selectedVolume.isGlobal);
                    
                    EditorGUILayout.EndVertical();
                }
                
                EditorGUI.indentLevel--;
            }
            
            // 后期效果隔离工具
            showEffectIsolation = EditorGUILayout.Foldout(showEffectIsolation, "后期效果隔离工具");
            if (showEffectIsolation)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField("可用后期效果:");
                
                // 这里应该显示所有可用的后期效果
                string[] effectNames = { " bloom", "Depth of Field", "Motion Blur", "Vignette", "Chromatic Aberration", "Color Grading", "Ambient Occlusion", "Sharpen" };
                
                foreach (var effectName in effectNames)
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Label(effectName);
                    bool enabled = EditorGUILayout.Toggle(false, GUILayout.Width(50));
                    EditorGUILayout.EndHorizontal();
                }
                
                EditorGUILayout.Space();
                
                if (GUILayout.Button("重置所有效果"))
                {
                    ResetAllEffects();
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // A/B测试对比功能
            showABTest = EditorGUILayout.Foldout(showABTest, "A/B测试对比功能");
            if (showABTest)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                abTestMode = EditorGUILayout.Toggle("启用A/B测试", abTestMode);
                
                if (abTestMode)
                {
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("当前状态: " + (abTestState ? "B" : "A"));
                    
                    if (GUILayout.Button("切换 A/B"))
                    {
                        abTestState = !abTestState;
                        ToggleABTestState();
                    }
                    
                    if (GUILayout.Button("保存当前为 A"))
                    {
                        SaveABTestState(false);
                    }
                    
                    if (GUILayout.Button("保存当前为 B"))
                    {
                        SaveABTestState(true);
                    }
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private void DetectVolumeConflicts()
        {
            List<VolumeConflict> conflicts = new List<VolumeConflict>();
            
            for (int i = 0; i < sceneVolumes.Count; i++)
            {
                for (int j = i + 1; j < sceneVolumes.Count; j++)
                {
                    if (DoVolumesConflict(sceneVolumes[i], sceneVolumes[j]))
                    {
                        conflicts.Add(new VolumeConflict(sceneVolumes[i], sceneVolumes[j]));
                    }
                }
            }
            
            if (conflicts.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Volume冲突检测结果:");
                
                foreach (var conflict in conflicts)
                {
                    sb.AppendLine($"- {conflict.volume1.name} 和 {conflict.volume2.name} 可能存在冲突");
                    sb.AppendLine($"  原因: 优先级接近 ({conflict.volume1.priority} vs {conflict.volume2.priority})");
                }
                
                Debug.Log(sb.ToString());
            }
            else
            {
                Debug.Log("未检测到Volume冲突");
            }
        }
        
        private bool DoVolumesConflict(Volume volume1, Volume volume2)
        {
            if (volume1 == null || volume2 == null)
                return false;
            
            // 检查优先级是否接近
            float priorityDiff = Mathf.Abs(volume1.priority - volume2.priority);
            if (priorityDiff < 10f)
            {
                return true;
            }
            
            return false;
        }
        
        private void ResetAllEffects()
        {
            // 重置所有后期效果到默认状态
            Debug.Log("重置所有后期效果");
        }
        
        private void ToggleABTestState()
        {
            // 切换A/B测试状态
            Debug.Log("切换A/B测试状态: " + (abTestState ? "B" : "A"));
        }
        
        private void SaveABTestState(bool isB)
        {
            // 保存当前状态为A或B
            Debug.Log("保存当前状态为: " + (isB ? "B" : "A"));
        }
        
        private struct VolumeConflict
        {
            public Volume volume1;
            public Volume volume2;
            
            public VolumeConflict(Volume v1, Volume v2)
            {
                volume1 = v1;
                volume2 = v2;
            }
        }
    }
}
