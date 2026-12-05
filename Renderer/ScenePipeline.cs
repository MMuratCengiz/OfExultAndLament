using System.Text;
using System.Text.Unicode;
using Engine.Template;
using MoonWorks.Graphics;
using MoonWorks.Storage;

namespace Engine;

public class ScenePipeline
{
    public GraphicsPipeline Instance { get; }

    public ScenePipeline(GraphicsContext context)
    {
        GraphicsPipelineCreateInfo createInfo = PipelineTemplates.NewGraphicsInfo();

        createInfo.VertexShader = ShaderCross.Create(
            context.Device, context.Storage, "Assets/Shaders/Forward/Forward.vert.hlsl", "main", ShaderCross.ShaderFormat.HLSL,
            ShaderStage.Vertex, true
        );
        createInfo.FragmentShader = ShaderCross.Create(
            context.Device, context.Storage, "Assets/Shaders/Forward/SolidColor.frag.hlsl", "main", ShaderCross.ShaderFormat.HLSL,
            ShaderStage.Fragment, true
        );
        createInfo.TargetInfo = new GraphicsPipelineTargetInfo
        {
            ColorTargetDescriptions =
            [
                new ColorTargetDescription
                {
                    BlendState = ColorTargetBlendState.NoBlend,
                    Format = context.Window.SwapchainFormat
                }
            ]
        };
        Instance = GraphicsPipeline.Create(context.Device, in createInfo);
    }
}