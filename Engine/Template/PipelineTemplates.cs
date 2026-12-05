using MoonWorks.Graphics;

namespace Engine.Template;

public static class PipelineTemplates
{
    public static GraphicsPipelineCreateInfo NewGraphicsInfo()
    {
        return new GraphicsPipelineCreateInfo
        {
            VertexInputState = new VertexInputState
            {
                VertexAttributes = [],
                VertexBufferDescriptions = [],
            },
            PrimitiveType = PrimitiveType.TriangleList,
            RasterizerState = new RasterizerState
            {
                
            },
            MultisampleState = new MultisampleState
            {
                
            },
            DepthStencilState = new DepthStencilState
            {
                
            },
            TargetInfo = new GraphicsPipelineTargetInfo()
            {
                ColorTargetDescriptions = []
            },
        };
    }
}