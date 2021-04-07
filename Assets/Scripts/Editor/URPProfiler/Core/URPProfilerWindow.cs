using UnityEditor;
using UnityEngine;
using URPProfiler.Core;
using System;

namespace URPProfiler
{
    public class URPProfilerWindow : EditorWindow
    {
        private URPProfilerCore core;
        private Vector2 moduleScrollPosition;
        private bool isMinimized = false;
        private float minimizeHeight = 30f;
        
        [MenuItem("Window/URP Profiler & Debug Toolkit", false, 2000)]
        public static void ShowWindow()
        {
            var window = GetWindow<URPProfilerWindow>(false, "URP Profiler", true);
            window.minSize = new Vector2(800, 600);
            window.Show();
        }
        
        private void OnEnable()
        {
            core = new URPProfilerCore();
            core.Initialize();
            core.OnThemeChanged += Repaint;
            core.OnModuleUpdated += Repaint;
        }
        
        private void OnDisable()
        {
            if (core != null)
            {
                core.OnThemeChanged -= Repaint;
                core.OnModuleUpdated -= Repaint;
            }
        }
        
        private void OnGUI()
        {
            ApplyTheme();
            
            if (isMinimized)
            {
                DrawMinimizedView();
                return;
            }
            
            DrawHeader();
            DrawMainContent();
        }
        
        private void DrawHeader()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            
            GUILayout.Label("URP Profiler & Debug Toolkit", EditorStyles.boldLabel);
            
            GUILayout.FlexibleSpace();
            
            // 主题切换
            core.CurrentTheme = (ThemeType)EditorGUILayout.EnumPopup(core.CurrentTheme, EditorStyles.toolbarPopup, GUILayout.Width(100));
            
            // 布局预设
            core.CurrentLayout = (LayoutPreset)EditorGUILayout.EnumPopup(core.CurrentLayout, EditorStyles.toolbarPopup, GUILayout.Width(120));
            
            // 最小化按钮
            if (GUILayout.Button(EditorGUIUtility.IconContent("CollapseWindow"), EditorStyles.toolbarButton, GUILayout.Width(30)))
            {
                isMinimized = true;
                minSize = new Vector2(400, minimizeHeight);
                maxSize = new Vector2(10000, minimizeHeight);
            }
            
            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawMinimizedView()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            
            GUILayout.Label("URP Profiler (Minimized)", EditorStyles.boldLabel);
            
            GUILayout.FlexibleSpace();
            
            if (GUILayout.Button(EditorGUIUtility.IconContent("ExpandWindow"), EditorStyles.toolbarButton, GUILayout.Width(30)))
            {
                isMinimized = false;
                minSize = new Vector2(800, 600);
                maxSize = new Vector2(10000, 10000);
            }
            
            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawMainContent()
        {
            EditorGUILayout.BeginHorizontal();
            
            // 左侧模块列表
            DrawModuleList();
            
            // 右侧模块内容
            DrawModuleContent();
            
            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawModuleList()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(200));
            
            moduleScrollPosition = EditorGUILayout.BeginScrollView(moduleScrollPosition);
            
            foreach (var module in core.GetAllModules())
            {
                if (GUILayout.Button(module.ModuleName, EditorStyles.toolbarButton))
                {
                    // 激活模块
                }
            }
            
            EditorGUILayout.EndScrollView();
            
            EditorGUILayout.EndVertical();
        }
        
        private void DrawModuleContent()
        {
            EditorGUILayout.BeginVertical();
            
            // 绘制当前选中模块的内容
            foreach (var module in core.GetAllModules())
            {
                module.OnGUI();
                EditorGUILayout.Space(20);
            }
            
            EditorGUILayout.EndVertical();
        }
        
        private void ApplyTheme()
        {
            var theme = core.CurrentTheme;
            if (theme == ThemeType.Auto)
            {
                theme = EditorGUIUtility.isProSkin ? ThemeType.Dark : ThemeType.Light;
            }
            
            // 主题应用逻辑
            if (theme == ThemeType.Dark)
            {
                // 暗色主题设置
            }
            else
            {
                // 亮色主题设置
            }
        }
        
        private void Update()
        {
            if (core != null && !isMinimized)
            {
                core.UpdateModules();
            }
        }
    }
}
