using UnityEditor;
using UnityEngine;
using URPProfiler.Core;

namespace URPProfiler.Core
{
    public abstract class BaseProfilerModule : IProfilerModule
    {
        public abstract string ModuleName { get; }
        public abstract string ModuleDescription { get; }
        
        public virtual void Initialize() { }
        public virtual void Update() { }
        public virtual void OnGUI() { }
        public virtual void OnEnable() { }
        public virtual void OnDisable() { }
    }
    
    public class RenderPipelineOverviewModule : BaseProfilerModule
    {
        public override string ModuleName => "渲染管线概览";
        public override string ModuleDescription => "实时渲染统计数据和URP资产配置查看";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 绘制调用次数、批处理统计");
            EditorGUILayout.LabelField("- 三角形/顶点数量");
            EditorGUILayout.LabelField("- 渲染纹理内存使用情况");
            EditorGUILayout.LabelField("- 光源数量及类型统计");
            EditorGUILayout.LabelField("- 阴影渲染开销");
            EditorGUILayout.LabelField("- URP资产配置查看器");
        }
    }
    
    public class LightShadowDebugModule : BaseProfilerModule
    {
        public override string ModuleName => "光源与阴影调试";
        public override string ModuleDescription => "光源可视化和阴影调试工具";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 光源影响范围可视化");
            EditorGUILayout.LabelField("- 实时光源参数修改");
            EditorGUILayout.LabelField("- 光源重叠和冲突检测");
            EditorGUILayout.LabelField("- 阴影级联可视化");
            EditorGUILayout.LabelField("- 阴影贴图实时查看器");
            EditorGUILayout.LabelField("- 阴影性能开销分析");
        }
    }
    
    public class MaterialShaderAnalysisModule : BaseProfilerModule
    {
        public override string ModuleName => "材质与着色器分析";
        public override string ModuleDescription => "材质实例浏览器和着色器调试视图";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 场景中所有材质列表");
            EditorGUILayout.LabelField("- 着色器变体统计");
            EditorGUILayout.LabelField("- 材质属性实时修改");
            EditorGUILayout.LabelField("- 法线/切线/双切线空间可视化");
            EditorGUILayout.LabelField("- UV坐标显示");
            EditorGUILayout.LabelField("- 深度/深度法线缓冲区查看");
        }
    }
    
    public class PostProcessingDebugModule : BaseProfilerModule
    {
        public override string ModuleName => "后期处理效果调试";
        public override string ModuleDescription => "Volume系统调试和后期效果隔离工具";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 当前生效的Volume堆栈显示");
            EditorGUILayout.LabelField("- Volume权重和混合可视化");
            EditorGUILayout.LabelField("- 单个后期效果启用/禁用");
            EditorGUILayout.LabelField("- 效果参数实时调节");
            EditorGUILayout.LabelField("- A/B测试对比功能");
        }
    }
    
    public class RenderTextureViewerModule : BaseProfilerModule
    {
        public override string ModuleName => "渲染纹理与缓冲区查看器";
        public override string ModuleDescription => "多格式渲染纹理查看和Mipmap级别查看器";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 颜色缓冲区（HDR/LDR切换显示）");
            EditorGUILayout.LabelField("- 深度/模板缓冲区");
            EditorGUILayout.LabelField("- 运动矢量缓冲区");
            EditorGUILayout.LabelField("- 自定义渲染纹理监控");
            EditorGUILayout.LabelField("- 实时切换不同Mip级别");
        }
    }
    
    public class CameraRenderSettingsModule : BaseProfilerModule
    {
        public override string ModuleName => "相机与渲染设置工具";
        public override string ModuleDescription => "多相机调试和抗锯齿对比工具";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 相机视锥体可视化");
            EditorGUILayout.LabelField("- 清除标志和背景色预览");
            EditorGUILayout.LabelField("- 裁剪平面调节");
            EditorGUILayout.LabelField("- 相机堆栈关系显示");
            EditorGUILayout.LabelField("- MSAA、FXAA、SMAA、TAA实时切换");
        }
    }
    
    public class PerformanceAnalysisModule : BaseProfilerModule
    {
        public override string ModuleName => "性能分析与优化";
        public override string ModuleDescription => "GPU性能分析和内存分析工具";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 着色器编译时间监控");
            EditorGUILayout.LabelField("- GPU帧时间分解");
            EditorGUILayout.LabelField("- 渲染通道耗时分析");
            EditorGUILayout.LabelField("- 纹理内存使用分析");
            EditorGUILayout.LabelField("- 网格内存统计");
            EditorGUILayout.LabelField("- 材质和着色器内存占用");
        }
    }
    
    public class SceneAnalysisModule : BaseProfilerModule
    {
        public override string ModuleName => "场景分析与验证";
        public override string ModuleDescription => "渲染层调试和LOD系统调试";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 渲染层遮挡关系可视化");
            EditorGUILayout.LabelField("- 层筛选测试工具");
            EditorGUILayout.LabelField("- LOD级别可视化（不同颜色）");
            EditorGUILayout.LabelField("- LOD切换距离调节");
            EditorGUILayout.LabelField("- LOD组信息显示");
        }
    }
    
    public class CustomTestToolsModule : BaseProfilerModule
    {
        public override string ModuleName => "自定义测试功能";
        public override string ModuleDescription => "测试场景生成器和自动化验证工具";
        
        public override void OnGUI()
        {
            EditorGUILayout.LabelField(ModuleName, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 标准测试材质球生成");
            EditorGUILayout.LabelField("- 光源阵列创建工具");
            EditorGUILayout.LabelField("- 阴影测试场景生成");
            EditorGUILayout.LabelField("- 渲染一致性检查");
            EditorGUILayout.LabelField("- 管线配置验证");
            EditorGUILayout.LabelField("- 性能基准测试");
        }
    }
}
