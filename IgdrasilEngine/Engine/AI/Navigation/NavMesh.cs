using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.AI.Navigation;

public class NavMesh
{
    private Triangle[] _triangles;

    public void Generate(Box2[] colliders)
    {
        
    }
    
    internal class Triangle
    {
        private Vector2[] _vertices;
        private Triangle[] _triangles;

        public Triangle(Vector2[] vertices, Box2[] colliders)
        {
            _vertices = vertices;
        }
    }
}