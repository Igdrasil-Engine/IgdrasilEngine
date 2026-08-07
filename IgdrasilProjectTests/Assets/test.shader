Shader "test"
{
    Pass "Main"
    {
        Vertex = """
        #version 330 core
        
        layout(location = 0) in vec2 Position;
        layout(location = 1) in vec2 UV;
        
        uniform mat4 transform;
        uniform float zIndex;
        
        out vec2 uv;
        
        void main(void)
        {
            uv = UV;
        
            vec4 pos = transform * vec4(Position, zIndex, 1.0);
            gl_Position = pos;
        }                             
        """
        Fragment = """
        #version 330
        
        out vec4 outputColor;
        
        uniform vec4 color;
        in vec2 uv;
        
        uniform sampler2D tex;
        
        void main()
        {
            outputColor = texture(tex, uv) * color;
        }
        """
    }
}
