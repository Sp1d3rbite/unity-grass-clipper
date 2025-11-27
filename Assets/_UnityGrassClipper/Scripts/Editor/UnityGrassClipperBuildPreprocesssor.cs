using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class UnityGrassClipperBuildPreprocesssor : IPreprocessBuildWithReport
{
    private const string replacementShaderName = "Hidden/TerrainEngine/Details/UniversalPipeline/BillboardWavingDoublePass_Clipped";

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        ReplaceShader();
    }

    [DidReloadScripts]
    [InitializeOnLoadMethod]
    private static void ReplaceShader()
    {
        if (GraphicsSettings.TryGetRenderPipelineSettings<UniversalRenderPipelineRuntimeShaders>(out var shadersResources))
        {
            if (shadersResources.terrainDetailGrassBillboardShader.name != replacementShaderName)
            {
                Shader replacementShader = Shader.Find(replacementShaderName);        
                shadersResources.terrainDetailGrassBillboardShader = replacementShader;
            }
        }
    }
}
