using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Render.PathTracing;

// public class PathTracingRunner : IDisposable
// {
//   private static readonly uint[] LocalSize = { 32, 32 };
//
//   private readonly Dictionary<string, int> _shaders;
//   public uint Width { get; }
//   public uint Height { get; }
//
//   private readonly float[] _data;
//
//   public ReadOnlySpan<float> Data
//   {
//     get
//     {
//       if (!_isUpdated) return _data;
//       _dataBuffer.Read<float>(_data);
//       _isUpdated = false;
//       return _data;
//     }
//   }
//
//   private bool _isUpdated;
//
//   public Vector3 Position = Vector3.Zero;
//   public Quaternion Rotation = new Quaternion(Vector3.Right, 0);
//
//   public float MaxDistance = 1000;
//   public float Exposure = 0.1f;
//   public float Fov = 60;
//
//   private int _maxIntersections = 4;
//
//   public int MaxIntersections
//   {
//     get => _maxIntersections;
//     set
//     {
//       _maxIntersections = value;
//       _intersectionBuffer.Dispose();
//       _intersectionBuffer = _context.CreateBuffer<float>(MemFlags.ReadWrite,
//         (uint)(LocalSize[0] * LocalSize[1] * _maxIntersections * 4), null);
//     }
//   }
//
//   public Vector3 BackgroundColor = Vector3.Zero;
//
//   private float _lastDelta = 0.1f;
//
//   public readonly Cube[] Objects;
//   private readonly RenderCube[] _objects;
//   private readonly ComputeBuffer _objectBuffer;
//   private ComputeBuffer _intersectionBuffer;
//
//
//   public PathTracingRunner(ComputeContext context, uint width, uint height,
//     Dictionary<string, PathTracingShader> shaders, Cube[] objects)
//   {
//     _context = context;
//     Width = width;
//     Height = height;
//     _data = new float[Width * Height * 3];
//     _dataBuffer = _context.CreateBuffer<float>(MemFlags.ReadWrite, _data);
//     _intersectionBuffer = _context.CreateBuffer<float>(MemFlags.ReadWrite,
//       (uint)(LocalSize[0] * LocalSize[1] * MaxIntersections * 4), null);
//
//     var rdfInjection = "";
//     var colorInjection = "";
//     _shaders = new Dictionary<string, int>();
//     var id = 0;
//     foreach (var (name, shader) in shaders)
//     {
//       _shaders[name] = id;
//       rdfInjection += $"if (geometry.shader == {id}) {{\n{shader.RayDistributionFunction}\n}}";
//       colorInjection += $"if (geometry.shader == {id}) {{\n{shader.ColorFunction}\n}}";
//       id++;
//     }
//
//     var code = $$"""
//                  typedef struct {
//                    float3 pos;
//                    float4 rotation;
//                  
//                    float maxDistance;
//                    float decay;
//                    float fov;
//                    int maxIntersections;
//                    bool inside;
//                  
//                    float3 bgColor;
//                  } Camera;
//
//                  typedef struct {
//                    float3 pos;
//                    float3 dir;
//                    bool inside;
//                  } Ray;
//
//                  typedef struct {
//                    float3 pos;
//                    float3 size;
//                    float4 rotation;
//                  
//                    float3 color;
//                    int shader;
//                  } Cube;
//
//                  Ray applyRayDistributionFunction(Ray ray, Cube geometry, float3 point) {
//                  {{rdfInjection}}
//                  }
//
//                  float3 applyColorFunction(float3 color, Cube geometry, float3 point) {
//                  {{colorInjection}}
//                  }
//
//                  float2 intersects(float3 ro, float3 rd, Cube cube) {
//                    float3 m =
//                        (float3)(1.0) / rd; // can precompute if traversing a set of aligned boxes
//                    float3 n = m * ro;      // can precompute if traversing a set of aligned boxes
//                    float3 k = fabs(m) * cube.size;
//                    float3 t1 = -n - k;
//                    float3 t2 = -n + k;
//                    float tN = max(max(t1.x, t1.y), t1.z);
//                    float tF = min(min(t2.x, t2.y), t2.z);
//                    if (tN > tF || tF < 0.0)
//                      return (float2)(-1.0); // no intersection
//                    return (float2)(tN, tF);
//                  }
//
//                  static float3 qrotate(const float3 v, const float4 q) {
//                    // rotates vector by quaternion
//                  private
//                    const float3 quat_vector = {q.x, q.y, q.z};
//                  private
//                    const float quat_scalar = q.w;
//
//                  private
//                    const float3 t = 2.0f * cross(quat_vector, v);
//                  private
//                    float3 rotated_vector = v + (quat_scalar * t) + cross(quat_vector, t);
//                  
//                    return rotated_vector;
//                  }
//
//                  __kernel void render(__global float3 *data, uint width, uint height,
//                                       __constant Camera *camera, __global Cube *objects,
//                                       uint objectsCount, __local float *intersections) {
//                    int x = get_local_id(0) + get_local_size(0) * get_global_id(0);
//                    int y = get_local_id(1) + get_local_size(1) * get_global_id(1);
//                    if (x >= width || y >= height)
//                      return;
//                    int index = (x + y * width) * 3;
//                    int objBufferIndex = (get_local_id(0) + get_local_size(0) * get_local_id(1)) *
//                                         camera->maxIntersections * 4;
//                  
//                    for (int i = 0; i < 3; i++)
//                      data[index + i] *= camera->decay;
//                  
//                    float2 angles = (float2)((x / width - 0.5), (y - 0.5 * height) / width) *
//                                    (camera->fov * 0.1745f);
//                    float3 dir = (float3)(sin(angles.y) * cos(angles.x), cos(angles.y),
//                                          sin(angles.y) * sin(angles.x));
//                    Ray ray = {camera->pos, qrotate(dir, camera->rotation), camera->inside};
//                  
//                    int intersectionCount = 0;
//                    int iMin = -1;
//                    float minDst = -1;
//                    float3 minPos;
//                    while (intersectionCount < camera->maxIntersections) {
//                      iMin = -1;
//                      minDst = camera->maxDistance;
//                      for (int i = 1; i < objectsCount; i++) {
//                          Cube obj = objects[i];
//                        float3 ro = obj.pos - qrotate(obj.pos - ray.pos, obj.rotation);
//                        float3 rd = qrotate(dir, obj.rotation);
//                        // TODO: Test rotate ray 
//                        float2 t = intersects(ro, rd, obj);
//                  
//                        float nearest = max(t.x, t.y);
//                        if (t.x > 0 && t.x < nearest)
//                          nearest = t.x;
//                        if (t.y > 0 && t.y < nearest)
//                          nearest = t.y;
//                  
//                        float3 pos = ray.pos + ray.dir * nearest;
//                        float dst = distance(ray.pos, pos);
//                        if (dst < 1e-5)
//                          continue;
//                        if (dst < minDst) {
//                          iMin = i;
//                          minDst = dst;
//                          minPos = pos;
//                        }
//                      }
//                      if (iMin == -1)
//                        break;
//                      ray = applyRayDistributionFunction(ray, objects[iMin], minPos);
//                      intersections[intersectionCount] = iMin;
//                      intersections[intersectionCount + 1] = minPos.x;
//                      intersections[intersectionCount + 2] = minPos.y;
//                      intersections[intersectionCount + 3] = minPos.z;
//                      intersectionCount++;
//                    }
//                  
//                    float3 color = camera->bgColor;
//                    for (int i = intersectionCount - 1; i < intersectionCount; i++) {
//                      color = applyColorFunction(color, objects[(int)intersections[i]],
//                                                 (float3)(intersections[intersectionCount + 1],
//                                                          intersections[intersectionCount + 2],
//                                                          intersections[intersectionCount + 3]));
//                    }
//                    float inv = 1 - camera->decay;
//                    data[index] = color.x * inv;
//                    data[index + 1] = color.y * inv;
//                    data[index + 2] = color.z * inv;
//                  }
//                  """;
//     _shader = _context.LoadShader(code);
//     _kernel = _shader.CreateKernel("render");
//
//
//     Objects = objects;
//     _objects = new RenderCube[objects.Length];
//     for (var i = 0; i < objects.Length; i++)
//       _objects[i] = new RenderCube(
//         objects[i].Position, objects[i].Size,
//         objects[i].Rotation.ToVector4(),
//         objects[i].Color, _shaders[objects[i].ShaderName]);
//     _objectBuffer = _context.CreateBuffer<RenderCube>(MemFlags.WriteOnly, _objects);
//   }
//
//   public void Clear()
//   {
//     Array.Clear(_data);
//     _dataBuffer.Write<float>(_data);
//   }
//
//   public void Render()
//   {
//     var start = DateTime.Now;
//     _kernel.SetArgument(0, _dataBuffer);
//     _kernel.SetArgument(1, Width);
//     _kernel.SetArgument(2, Height);
//
//     var inside = false;
//     foreach (var cube in Objects)
//     {
//       var dir = (Position - cube.Position) * cube.Rotation;
//       if (2 * MathF.Abs(dir.X) > cube.Size.X) continue;
//       if (2 * MathF.Abs(dir.Y) > cube.Size.Y) continue;
//       if (2 * MathF.Abs(dir.Z) > cube.Size.Z) continue;
//       inside = true;
//       break;
//     }
//
//
//     var decay = MathF.Pow(0.1f, _lastDelta / Exposure);
//     _kernel.SetArgument(3, new RenderCamera(
//       Position, Rotation.ToVector4(),
//       MaxDistance, decay,
//       Fov, MaxIntersections,
//       inside, BackgroundColor));
//
//     for (var i = 0; i < Objects.Length; i++)
//       _objects[i] = new RenderCube(
//         Objects[i].Position,
//         Objects[i].Size,
//         Objects[i].Rotation.ToVector4(),
//         Objects[i].Color,
//         _shaders[Objects[i].ShaderName]);
//     _objectBuffer.Write<RenderCube>(_objects);
//     _kernel.SetArgument(4, _objectBuffer);
//     _kernel.SetArgument(5, _objects.Length);
//     _kernel.SetArgument(6, _intersectionBuffer);
//     var globalSize = new[]
//     {
//       (Width + LocalSize[0] - 1) / LocalSize[0],
//       (Height + LocalSize[1] - 1) / LocalSize[1]
//     };
//     _context.ExecuteKernel(_kernel, globalSize, LocalSize);
//     _isUpdated = true;
//
//     _lastDelta = (DateTime.Now - start).Milliseconds / 1000.0f;
//   }
//
//   public void Dispose()
//   {
//     _dataBuffer.Dispose();
//   }
//
//   private struct RenderCamera
//   {
//     Vector3 pos;
//     Vector4 rotation;
//
//     float maxDistance;
//     float decay;
//     float fov;
//     int maxIntersections;
//     bool inside;
//
//     Vector3 bgColor;
//
//     public RenderCamera(Vector3 pos, Vector4 rotation, float maxDistance, float decay, float fov, int maxIntersections,
//       bool inside, Vector3 bgColor)
//     {
//       this.pos = pos;
//       this.rotation = rotation;
//       this.maxDistance = maxDistance;
//       this.decay = decay;
//       this.fov = fov;
//       this.maxIntersections = maxIntersections;
//       this.inside = inside;
//       this.bgColor = bgColor;
//     }
//   }
//
//   private struct RenderCube
//   {
//     Vector3 pos;
//     Vector3 size;
//     Vector4 rotation;
//
//     Vector3 color;
//     int shader;
//
//     public RenderCube(Vector3 pos, Vector3 size, Vector4 rotation, Vector3 color, int shader)
//     {
//       this.pos = pos;
//       this.size = size;
//       this.rotation = rotation;
//       this.color = color;
//       this.shader = shader;
//     }
//   }
// } 