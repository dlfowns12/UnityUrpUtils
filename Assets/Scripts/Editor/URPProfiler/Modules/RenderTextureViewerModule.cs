using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Collections.Generic;
using System.Text;

namespace URPProfiler.Modules
{
    public class RenderTextureViewerModule : URPProfiler.Core.BaseProfilerModule
    {
        public override string ModuleName => "渲染纹理与缓冲区查看器";
        public override string ModuleDescription => "多格式渲染纹理查看和Mipmap级别查看器";
        
        private Vector2 scrollPosition;
        private bool showRenderTextures = true;
        private bool showMipmapViewer = true;
        private bool showCustomTextures = true;
        
        private RenderTextureViewerMode viewerMode = RenderTextureViewerMode.Color;
        private bool hdrMode = false;
        private int mipLevel = 0;
        private float exposure = 1.0f;
        private float gamma = 2.2f;
        
        private List<RenderTexture> sceneRenderTextures = new List<RenderTexture>();
        private RenderTexture selectedRenderTexture = null;
        
        public enum RenderTextureViewerMode
        {
            Color,
            Depth,
            Stencil,
            MotionVectors
        }
        
        public override void Initialize()
        {
            base.Initialize();
        }
        
        public override void Update()
        {
            if (Application.isPlaying)
            {
                // 渲染纹理列表更新
                sceneRenderTextures.Clear();
                // 这里可以通过反射或其他方式收集场景中的渲染纹理
            }
        }
        
        public override void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // 多格式渲染纹理查看
            showRenderTextures = EditorGUILayout.Foldout(showRenderTextures, "多格式渲染纹理查看");
            if (showRenderTextures)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                // 查看模式选择
                viewerMode = (RenderTextureViewerMode)EditorGUILayout.EnumPopup("查看模式", viewerMode);
                
                // HDR/LDR切换
                if (viewerMode == RenderTextureViewerMode.Color)
                {
                    hdrMode = EditorGUILayout.Toggle("HDR模式", hdrMode);
                    if (hdrMode)
                    {
                        exposure = EditorGUILayout.Slider("曝光", exposure, 0.1f, 10.0f);
                        gamma = EditorGUILayout.Slider("伽马", gamma, 0.1f, 3.0f);
                    }
                }
                
                EditorGUILayout.Space();
                
                // 渲染纹理显示
                DrawRenderTexturePreview();
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // Mipmap级别查看器
            showMipmapViewer = EditorGUILayout.Foldout(showMipmapViewer, "Mipmap级别查看器");
            if (showMipmapViewer)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                if (selectedRenderTexture != null)
                {
                    int maxMipLevel = selectedRenderTexture.mipmapCount - 1;
                    mipLevel = EditorGUILayout.IntSlider("Mip级别", mipLevel, 0, maxMipLevel);
                    
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField($"当前Mip级别: {mipLevel}");
                    EditorGUILayout.LabelField($"分辨率: {selectedRenderTexture.width >> mipLevel}x{selectedRenderTexture.height >> mipLevel}");
                    
                    if (GUILayout.Button("可视化Mipmap链"))
                    {
                        VisualizeMipmapChain(selectedRenderTexture);
                    }
                }
                else
                {
                    EditorGUILayout.HelpBox("请选择一个渲染纹理", MessageType.Info);
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            // 自定义渲染纹理监控
            showCustomTextures = EditorGUILayout.Foldout(showCustomTextures, "自定义渲染纹理监控");
            if (showCustomTextures)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.BeginVertical(GUI.skin.box);
                
                EditorGUILayout.LabelField("场景渲染纹理:");
                
                foreach (var rt in sceneRenderTextures)
                {
                    if (rt != null)
                    {
                        EditorGUILayout.BeginHorizontal();
                        if (GUILayout.Button(rt.name, EditorStyles.label))
                        {
                            selectedRenderTexture = rt;
                        }
                        EditorGUILayout.LabelField($"{rt.width}x{rt.height}", GUILayout.Width(100));
                        EditorGUILayout.EndHorizontal();
                    }
                }
                
                if (sceneRenderTextures.Count == 0)
                {
                    EditorGUILayout.HelpBox("场景中没有找到渲染纹理", MessageType.Info);
                }
                
                EditorGUILayout.EndVertical();
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        private void DrawRenderTexturePreview()
        {
            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField("渲染纹理预览:");
            
            // 这里应该显示当前选择的渲染纹理或缓冲区
            // 实际实现需要从URP获取对应的渲染纹理
            
            // 示例: 绘制一个示例纹理
            Texture2D previewTexture = CreatePreviewTexture();
            if (previewTexture != null)
            {
                float aspectRatio = (float)previewTexture.width / previewTexture.height;
                float previewHeight = 200f;
                float previewWidth = previewHeight * aspectRatio;
                
                GUI.DrawTexture(new Rect(10, 10, previewWidth, previewHeight), previewTexture, ScaleMode.ScaleToFit, false, 1.0f);
                
                // 清理
                DestroyImmediate(previewTexture);
            }
            
            EditorGUILayout.EndVertical();
        }
        
        private Texture2D CreatePreviewTexture()
        {
            int width = 256;
            int height = 256;
            Texture2D texture = new Texture2D(width, height);
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color color = Color.black;
                    
                    switch (viewerMode)
                    {
                        case RenderTextureViewerMode.Color:
                            color = new Color((float)x / width, (float)y / height, 0.5f, 1.0f);
                            break;
                        case RenderTextureViewerMode.Depth:
                            float depth = (float)y / height;
                            color = new Color(depth, depth, depth, 1.0f);
                            break;
                        case RenderTextureViewerMode.Stencil:
                            color = (x % 16 == 0 || y % 16 == 0) ? Color.white : Color.black;
                            break;
                        case RenderTextureViewerMode.MotionVectors:
                            Vector2 motion = new Vector2((float)x / width - 0.5f, (float)y / height - 0.5f);
                            color = new Color(motion.x + 0.5f, motion.y + 0.5f, 0, 1.0f);
                            break;
                    }
                    
                    texture.SetPixel(x, y, color);
                }
            }
            
            texture.Apply();
            return texture;
        }
        
        private void VisualizeMipmapChain(RenderTexture renderTexture)
        {
            if (renderTexture == null)
                return;
            
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Mipmap链可视化:");
            
            for (int i = 0; i < renderTexture.mipmapCount; i++)
            {
                int mipWidth = renderTexture.width >> i;
                int mipHeight = renderTexture.height >> i;
                sb.AppendLine($"Mip {i}: {mipWidth}x{mipHeight}");
            }
            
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
