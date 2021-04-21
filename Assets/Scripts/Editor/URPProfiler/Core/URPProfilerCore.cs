using UnityEditor;
using UnityEngine;
using System;
using System.Collections.Generic;

namespace URPProfiler.Core
{
    public class URPProfilerCore
    {
        public static URPProfilerCore Instance { get; private set; }
        
        public event Action OnModuleUpdated;
        public event Action OnThemeChanged;
        
        private Dictionary<string, IProfilerModule> modules = new Dictionary<string, IProfilerModule>();
        private ThemeType currentTheme = ThemeType.Auto;
        private LayoutPreset currentLayout = LayoutPreset.Default;
        
        public ThemeType CurrentTheme
        {
            get { return currentTheme; }
            set
            {
                if (currentTheme != value)
                {
                    currentTheme = value;
                    OnThemeChanged?.Invoke();
                }
            }
        }
        
        public LayoutPreset CurrentLayout
        {
            get { return currentLayout; }
            set
            {
                if (currentLayout != value)
                {
                    currentLayout = value;
                    ApplyLayoutPreset(value);
                }
            }
        }
        
        public void Initialize()
        {
            if (Instance == null)
            {
                Instance = this;
                LoadModules();
                LoadSettings();
            }
        }
        
        private void LoadModules()
        {
            // 核心模块注册
            RegisterModule(new URPProfiler.Modules.RenderPipelineOverviewModule());
            RegisterModule(new URPProfiler.Modules.LightShadowDebugModule());
            RegisterModule(new URPProfiler.Modules.MaterialShaderAnalysisModule());
            RegisterModule(new URPProfiler.Modules.PostProcessingDebugModule());
            RegisterModule(new URPProfiler.Modules.RenderTextureViewerModule());
            RegisterModule(new URPProfiler.Modules.CameraRenderSettingsModule());
            RegisterModule(new URPProfiler.Modules.PerformanceAnalysisModule());
            RegisterModule(new URPProfiler.Modules.SceneAnalysisModule());
            RegisterModule(new URPProfiler.Modules.CustomTestToolsModule());
        }
        
        public void RegisterModule(IProfilerModule module)
        {
            if (!modules.ContainsKey(module.ModuleName))
            {
                modules[module.ModuleName] = module;
                module.Initialize();
            }
        }
        
        public T GetModule<T>() where T : IProfilerModule
        {
            foreach (var module in modules.Values)
            {
                if (module is T)
                {
                    return (T)module;
                }
            }
            return default;
        }
        
        public IProfilerModule GetModule(string moduleName)
        {
            modules.TryGetValue(moduleName, out var module);
            return module;
        }
        
        public IEnumerable<IProfilerModule> GetAllModules()
        {
            return modules.Values;
        }
        
        public void UpdateModules()
        {
            foreach (var module in modules.Values)
            {
                module.Update();
            }
            OnModuleUpdated?.Invoke();
        }
        
        private void ApplyLayoutPreset(LayoutPreset preset)
        {
            // 应用布局预设逻辑
        }
        
        private void LoadSettings()
        {
            // 加载保存的设置
        }
        
        public void SaveSettings()
        {
            // 保存设置
        }
    }
    
    public interface IProfilerModule
    {
        string ModuleName { get; }
        string ModuleDescription { get; }
        
        void Initialize();
        void Update();
        void OnGUI();
        void OnEnable();
        void OnDisable();
    }
    
    public enum ThemeType
    {
        Auto,
        Light,
        Dark
    }
    
    public enum LayoutPreset
    {
        Default,
        ArtMode,
        ProgrammerMode,
        PerformanceMode
    }
}
