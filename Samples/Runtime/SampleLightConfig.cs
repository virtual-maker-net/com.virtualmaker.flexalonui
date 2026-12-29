using UnityEngine;
using UnityEngine.Rendering;

namespace Flexalon.Samples
{
    [ExecuteAlways]
    public class SampleLightConfig : MonoBehaviour
    {
        public float StandardIntensity = 3.14f;
        public float HDRPIntensity = 20000f;

        void Update()
        {
            var light = GetComponent<Light>();
            if (light)
            {
                var renderPipeline = GraphicsSettings.currentRenderPipeline;
                if (renderPipeline?.GetType().Name.Contains("HDRenderPipelineAsset") ?? false)
                {
                    light.intensity =  HDRPIntensity;
                }
                else
                {
                    light.intensity = StandardIntensity;
                }
            }
        }
    }
}