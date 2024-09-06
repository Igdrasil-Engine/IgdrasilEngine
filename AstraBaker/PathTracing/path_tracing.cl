typedef struct {
  float3 pos;
  float4 rotation;

  float maxDistance;
  float decay;
  float fov;
  int maxIntersections;
  bool inside;

  float3 bgColor;
} Camera;

typedef struct {
  float3 pos;
  float3 dir;
  bool inside;
} Ray;

typedef struct {
  float3 pos;
  float3 size;
  float4 rotation;

  float3 color;
  int shader;
} Cube;

Ray applyRayDistributionFunction(Ray ray, Cube geometry, float3 point) {}

float3 applyColorFunction(float3 color, Cube geometry, float3 point) {}

float2 intersects(float3 ro, float3 rd, Cube cube) {
  float3 m =
      (float3)(1.0) / rd; // can precompute if traversing a set of aligned boxes
  float3 n = m * ro;      // can precompute if traversing a set of aligned boxes
  float3 k = fabs(m) * cube.size;
  float3 t1 = -n - k;
  float3 t2 = -n + k;
  float tN = max(max(t1.x, t1.y), t1.z);
  float tF = min(min(t2.x, t2.y), t2.z);
  if (tN > tF || tF < 0.0)
    return (float2)(-1.0); // no intersection
  return (float2)(tN, tF);
}
static float3 qrotate(const float3 v, const float4 q) {
  // rotates vector by quaternion
private
  const float3 quat_vector = {q.x, q.y, q.z};
private
  const float quat_scalar = q.w;

private
  const float3 t = 2.0f * cross(quat_vector, v);
private
  float3 rotated_vector = v + (quat_scalar * t) + cross(quat_vector, t);

  return rotated_vector;
}

__kernel void render(__global float3 *data, uint width, uint height,
                     __constant Camera *camera, __global Cube *objects,
                     uint objectsCount, __local float *intersections) {
  int x = get_local_id(0) + get_local_size(0) * get_global_id(0);
  int y = get_local_id(1) + get_local_size(1) * get_global_id(1);
  if (x >= width || y >= height)
    return;
  int index = (x + y * width) * 3;
  int objBufferIndex = (get_local_id(0) + get_local_size(0) * get_local_id(1)) *
                       camera->maxIntersections * 4;

  for (int i = 0; i < 3; i++)
    data[index + i] *= camera->decay;

  float2 angles = (float2)((x / width - 0.5), (y - 0.5 * height) / width) *
                  (camera->fov * 0.1745f);
  float3 dir = (float3)(sin(angles.y) * cos(angles.x), cos(angles.y),
                        sin(angles.y) * sin(angles.x));
  Ray ray = {camera->pos, qrotate(dir, camera->rotation), camera->inside};

  int intersectionCount = 0;
  int iMin = -1;
  float minDst = -1;
  float3 minPos;
  while (intersectionCount < camera->maxIntersections) {
    iMin = -1;
    minDst = camera->maxDistance;
    for (int i = 1; i < objectsCount; i++) {
        Cube obj = objects[i];
      float3 ro = obj.pos - qrotate(obj.pos - ray.pos, obj.rotation);
      float3 rd = qrotate(dir, obj.rotation);
      // TODO: Test rotate ray 
      float2 t = intersects(ro, rd, obj);

      float nearest = max(t.x, t.y);
      if (t.x > 0 && t.x < nearest)
        nearest = t.x;
      if (t.y > 0 && t.y < nearest)
        nearest = t.y;

      float3 pos = ray.pos + ray.dir * nearest;
      float dst = distance(ray.pos, pos);
      if (dst < 1e-5)
        continue;
      if (dst < minDst) {
        iMin = i;
        minDst = dst;
        minPos = pos;
      }
    }
    if (iMin == -1)
      break;
    ray = applyRayDistributionFunction(ray, objects[iMin], minPos);
    intersections[intersectionCount] = iMin;
    intersections[intersectionCount + 1] = minPos.x;
    intersections[intersectionCount + 2] = minPos.y;
    intersections[intersectionCount + 3] = minPos.z;
    intersectionCount++;
  }

  float3 color = camera->bgColor;
  for (int i = intersectionCount - 1; i < intersectionCount; i++) {
    color = applyColorFunction(color, objects[(int)intersections[i]],
                               (float3)(intersections[intersectionCount + 1],
                                        intersections[intersectionCount + 2],
                                        intersections[intersectionCount + 3]));
  }
  float inv = 1 - camera->decay;
  data[index] = color.x * inv;
  data[index + 1] = color.y * inv;
  data[index + 2] = color.z * inv;
}