Shader "Mapped/Unlit"
{
    Properties
    {
        Vector4 Tint "Main Tint" = (1, 0.5, 0.25, 1)
        Texture2D MainTex = "white"
    }

    Bindings
    {
        Property Tint -> color
        Property MainTex -> tex
        Engine ObjectToWorld -> model_matrix transpose
    }

    Pass "Forward"
    {
        Vertex = """
        #version 330 core
        layout(location = 0) in vec3 Position;
        uniform mat4 model_matrix;
        void main()
        {
            gl_Position = model_matrix * vec4(Position, 1.0);
        }
        """
        Fragment = """
        #version 330 core
        out vec4 outputColor;
        uniform vec4 color;
        void main()
        {
            outputColor = color;
        }
        """
    }
}
