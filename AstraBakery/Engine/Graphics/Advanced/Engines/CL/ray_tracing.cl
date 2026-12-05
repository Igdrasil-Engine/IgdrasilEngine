struct Ray {
    float3 origin;
    float3 direction;
    uint prev_phase_id;
    uint phase_id;
    uint flags;
    uint property_shift;
    float4 payload;
};

struct HitRecord {
    struct Ray ray;
    bool hit; // Indicates if the ray hit something
    float3 point;
    uint geometry_id;
    float force;
};

struct Geometry {
    float16 transform; // 4x4 matrix for transformation
    uint type; // Geometry type (0: sphere, 1: cube, 2: plane, 3: triangle, 4: cylinder)
    uint material_id; // ID of the materialD
    uint property_shift; // Property shift for material properties
    uint phase_id; // Phase ID for volumetric effects
    char name[48]; // Name of geometry and padding to 64 bytes
};

float determinant(float m00, float m01, float m02,
                  float m10, float m11, float m12,
                  float m20, float m21, float m22) {
    return m00 * (m11 * m22 - m12 * m21)
    - m01 * (m10 * m22 - m12 * m20) 
    + m02 * (m10 * m21 - m11 * m20);
}

float16 inverse(float16 m) {
    float16 inv = (float16)(
        determinant(
            m[5], m[6], m[7],
            m[9], m[10], m[11],
            m[13], m[14], m[15]
        ),
        -determinant(
            m[1], m[2], m[3],
            m[9], m[10], m[11],
            m[13], m[14], m[15]
        ),
        determinant(
            m[1], m[2], m[3],
            m[5], m[6], m[7],
            m[13], m[14], m[15]
        ),
        -determinant(
            m[1], m[2], m[3],
            m[5], m[6], m[7],
            m[9], m[10], m[11]
        ),

        -determinant(
            m[4], m[6], m[7],
            m[8], m[10], m[11],
            m[12], m[14], m[15]
        ),
        determinant(
            m[0], m[2], m[3],
            m[8], m[10], m[11],
            m[12], m[14], m[15]
        ),
        -determinant(
            m[0], m[2], m[3],
            m[4], m[6], m[7],
            m[12], m[14], m[15]
        ),
        determinant(
            m[0], m[2], m[3],
            m[4], m[6], m[7],
            m[8], m[10], m[11]
        ),

        determinant(
            m[4], m[5], m[7],
            m[8], m[9], m[11],
            m[12], m[13], m[15]
        ),
        -determinant(
            m[0], m[1], m[3],
            m[8], m[9], m[11],
            m[12], m[13], m[15]
        ),
        determinant(
            m[0], m[1], m[3],
            m[4], m[5], m[7],
            m[12], m[13], m[15]
        ),
        -determinant(
            m[0], m[1], m[3],
            m[4], m[5], m[7],
            m[8], m[9], m[11]
        ),

        -determinant(
            m[4], m[5], m[6],
            m[8], m[9], m[10],
            m[12], m[13], m[14]
        ),
        determinant(
            m[0], m[1], m[2],
            m[8], m[9], m[10],
            m[12], m[13], m[14]
        ),
        -determinant(
            m[0], m[1], m[2],
            m[4], m[5], m[6],
            m[12], m[13], m[14]
        ),
        determinant(
            m[0], m[1], m[2],
            m[4], m[5], m[6],
            m[8], m[9], m[10]
        )
    );
    float det = m[0] * inv[0] + m[1] * inv[4] + m[2] * inv[8] + m[3] * inv[12];
    if (det == 0) return 0; // Singular matrix, no inverse
    return inv / det; // Normalize the inverse matrix
}

float4 mul(
    float16 m,
    float3 v,
    float w
) {
    return (float4)(
        m[0] * v.x + m[1] * v.y + m[2] * v.z + m[3] * w,
        m[4] * v.x + m[5] * v.y + m[6] * v.z + m[7] * w,
        m[8] * v.x + m[9] * v.y + m[10] * v.z + m[11] * w,
        m[12] * v.x + m[13] * v.y + m[14] * v.z + m[15] * w
    );
}


bool intersect(
    struct Ray ray,
    struct Geometry geometry,
    float3* hitPoint
) { 
    // Transform ray to object space
    float16 invTransform = inverse(geometry.transform);
    float4 rayOrigin = mul(invTransform, ray.origin, 1.0f);
    float4 rayDirection = mul(invTransform, ray.direction, 0.0f);
    rayOrigin /= rayOrigin.w; // Homogeneous coordinates
    rayDirection = normalize(rayDirection); // Normalize direction vector

    switch (geometry.type) {
        case 0: // Sphere
        {
            // Unit sphere intersection logic
            float3 oc = rayOrigin.xyz;
            float b = 2.0f * dot(oc, rayDirection.xyz);
            float c = dot(oc, oc) - 1.0f; // Sphere radius = 1.0
            float discriminant = b * b - 4.0f * c;
            if (discriminant < 0) return false;
            float sq = sqrt(discriminant);
            float t = -(b + sq) * 0.5f;
            if (t < 0) {
                t = (-b + sq) * 0.5f; 
                if (t < 0) return false; // No intersection
            }
            float3 pt = rayOrigin.xyz + t * rayDirection.xyz;
            float4 wpt = mul(geometry.transform, pt, 1.0f); // Transform hit point to world space
            hitPoint[0] = wpt.xyz / wpt.w; // Transform hit point back to world space
            return true;
        }
        case 1: // Cube
        {
            float3 invDir = 1.0f / rayDirection.xyz;
            float3 t0 = (-1.0f - rayOrigin.xyz) * invDir;
            float3 t1 = ( 1.0f - rayOrigin.xyz) * invDir;
            
            float3 tMinVec = fmin(t0, t1);
            float3 tMaxVec = fmax(t0, t1);
            
            float tMin = fmax(fmax(tMinVec.x, tMinVec.y), tMinVec.z);
            float tMax = fmin(fmin(tMaxVec.x, tMaxVec.y), tMaxVec.z);
            
            if (tMin > tMax || tMax < 0.0f) return false;

            float t = tMin >= 0.0f ? tMin : tMax;
            float3 pt = rayOrigin.xyz + t * rayDirection.xyz;
            float4 wpt = mul(geometry.transform, pt, 1.0f);
            hitPoint[0] = wpt.xyz / wpt.w;
            return true;
        }
        case 2: // Plane
        {
            // Unit plane intersection logic
            float3 normal = (float3)(0.0f, 1.0f, 0.0f); // Plane normal
            float denom = dot(normal, rayDirection.xyz);
            if (fabs(denom) > 1e-6) {
                float t = -dot(normal, rayOrigin.xyz) / denom;
                if (t < 0) return false; // No intersection

                float3 pt = rayOrigin.xyz + t * rayDirection.xyz;
                if (pt.x < -1.0f || pt.x > 1.0f || pt.z < -1.0f || pt.z > 1.0f)
                    return false;
                float4 wpt = mul(geometry.transform, pt, 1.0f); // Transform hit point to world space
                hitPoint[0] = wpt.xyz / wpt.w; // Transform hit point back to world space
                return true;
            }
            return false; // No intersection
        }
        case 3: // Triangle
        {
            // Unit equilateral triangle with h=2 and start (0, 1, 0) intersection logic
            float3 v0 = (float3)(0.0f, 0.73205080756887729352744634150587f, 0.0f);
            float3 v1 = (float3)(-1.0f, -1.0f, 0.0f);
            float3 v2 = (float3)(1.0f, -1.0f, 0.0f);
            float3 e1 = v1 - v0;
            float3 e2 = v2 - v0;
            float3 p = cross(rayDirection.xyz, e2);
            float det = dot(e1, p);
            if (fabs(det) < 1e-6) return false; // No intersection
            float invDet = 1.0f / det;
            float3 t = rayOrigin.xyz - v0;
            float u = dot(t, p) * invDet;
            if (u < 0.0f || u > 1.0f) return false; // No intersection
            float3 q = cross(t, e1);
            float v = dot(rayDirection.xyz, q) * invDet;
            if (v < 0.0f || u + v > 1.0f) return false; // No intersection
            float tHit = dot(e2, q) * invDet;
            if (tHit < 0) return false; // No intersection
            
            float3 pt = rayOrigin.xyz + tHit * rayDirection.xyz;
            float4 wpt = mul(geometry.transform, pt, 1.0f); // Transform hit point to world space
            hitPoint[0] = wpt.xyz / wpt.w; // Transform hit point back to world space
            return true;
        }
        case 4: // Cylinder
        {
           float3 d = rayDirection.xyz;
            float3 o = rayOrigin.xyz;

            float a = d.x * d.x + d.z * d.z;
            float b = 2.0f * (o.x * d.x + o.z * d.z);
            float c = o.x * o.x + o.z * o.z - 1.0f;

            float disc = b * b - 4.0f * a * c;
            if (disc < 0.0f) return false;

            float sqrtDisc = sqrt(disc);
            float t0 = (-b - sqrtDisc) / (2.0f * a);
            float t1 = (-b + sqrtDisc) / (2.0f * a);

            float t = -1.0f;
            for (int i = 0; i < 2; i++) {
                float cand = (i == 0) ? t0 : t1;
                if (cand > 0.0f) {
                    float y = o.y + cand * d.y;
                    if (y >= -1.0f && y <= 1.0f) {
                        t = cand;
                        break;
                    }
                }
            }

            // If no valid t from side, try caps (optional)
            if (t < 0.0f && fabs(d.y) > 1e-6) {
                for (float yCap = -1.0f; yCap <= 1.0f; yCap += 2.0f) {
                    float tCap = (yCap - o.y) / d.y;
                    float2 p = (float2)(o.x + tCap * d.x, o.z + tCap * d.z);
                    if (dot(p, p) <= 1.0f && tCap > 0.0f) {
                        t = tCap;
                        break;
                    }
                }
            }

            if (t < 0.0f) return false;

            float3 pt = rayOrigin.xyz + t * rayDirection.xyz;
            float4 wpt = mul(geometry.transform, pt, 1.0f);
            hitPoint[0] = wpt.xyz / wpt.w;
            return true;
        }
        default:
            return false; // No intersection
    }
}
float3 computeNormal(
    float3 hitPoint, // Point in global space
    struct Geometry geometry
) {
    float16 invTransform = inverse(geometry.transform);
    float4 hitPointObj = mul(invTransform, hitPoint, 1.0f);
    hitPointObj /= hitPointObj.w; // Homogeneous coordinates
   
    float3 normalObj;
    switch (geometry.type) {
        case 0: // Sphere
            normalObj = hitPointObj.xyz;
            break;
        case 1: // Cube
        {
            float3 p = hitPointObj.xyz;
            if (fabs(p.x) > fabs(p.y) && fabs(p.x) > fabs(p.z))
                normalObj = (float3)(copysign(1.0f, p.x), 0.0f, 0.0f);
            else if (fabs(p.y) > fabs(p.x) && fabs(p.y) > fabs(p.z))
                normalObj = (float3)(0.0f, copysign(1.0f, p.y), 0.0f);
            else
                normalObj = (float3)(0.0f, 0.0f, copysign(1.0f, p.z));
            break;
        }
        case 2: // Plane
        case 3: // Triangle
            normalObj = (float3)(0.0f, 1.0f, 0.0f);
            break;
        case 4: // Cylinder
        {
            float3 p = hitPointObj.xyz;
            if (fabs(p.y) >= 0.999f)
                normalObj = (float3)(0.0f, copysign(1.0f, p.y), 0.0f);
            else
                normalObj = (float3)(p.x, 0.0f, p.z);
            break;
        }
        default:
            normalObj = (float3)(0.0f, 0.0f, 0.0f);
    }
    return normalize(mul(geometry.transform, normalObj, 0.0f).xyz);
}

float3 reflect(
    float3 incident,
    float3 normal
) {
    return incident - 2.0f * dot(incident, normal) * normal; // Reflect vector calculation
}
float3 refract(
    float3 incident,
    float3 normal,
    float n1,
    float n2
) { // Vector Snell's law (https://ru.wikipedia.org/wiki/Закон_Снеллиуса)
    float d = dot(incident, normal);
    float factor = (n2 * n2 - n1 * n1) / (d * d) + 1.0f;
    if (factor < 0.0f) 
        return reflect(incident, normal); // Total internal reflection
    factor = sqrt(factor) - 1;
    return normalize(incident + (factor * d) * normal); // Refract vector calculation
}
float reflectionCoefficientSPolarized(
    float3 incident,
    float3 normal,
    float3 refraction,
    float n1,
    float n2
) {
    float cosDir = dot(incident, normal);
    float cosRef = dot(refraction, normal);
    
    return (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
}
float reflectionCoefficientPPolarized(
    float3 incident,
    float3 normal,
    float3 refraction,
    float n1,
    float n2
) {
    float cosDir = dot(incident, normal);
    float cosRef = dot(refraction, normal);
           
    return (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);
}
float reflectionCoefficientCombined(
    float3 incident,
    float3 normal,
    float3 refraction,
    float n1,
    float n2
) {
    float cosDir = dot(incident, normal);
    float cosRef = dot(refraction, normal);
    
    float rs = (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
    float rp = (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);
    
    return sqrt(rs * rs + rp * rp);
}

float shlikApprox(
    float3 incident,
    float3 normal,
    float n1,
    float n2
) {
    float cosDir = dot(incident, normal);
    float r0 = (n1 - n2) / (n1 + n2);
    r0 *= r0;
    float t = 1 - cosDir;
    float t2 = t * t;
    return r0 + (1 - r0) * t2 * t2 * t;
}

uint rotl(
    uint x,
    uint k
) { // Rotate left (x << k) | (x >> (32 - k))
    return (x << k) | (x >> (32 - k));
}
uint rotr(
    uint x,
    uint k
) { // Rotate right (x >> k) | (x << (32 - k))
    return (x >> k) | (x << (32 - k));
}

uint rehash(
    uint seed,
    uint salt
) { // Random number generator (XOR shift) and salt
    seed ^= salt;
    seed = rotl(seed, 13);
    salt ^= seed;
    salt = rotr(salt, 23);
    seed ^= salt;
    seed = rotl(seed, 11);
    salt ^= seed;
    salt = rotr(salt, 29);
    seed ^= salt;
    seed = rotl(seed, 7);
    salt ^= seed;
    salt = rotr(salt, 17);
    seed ^= salt;
    return seed;
}

struct Ray sampleRay(
    float3 hitPoint,
    struct Geometry geometry,
    struct Ray ray,
    uint seed,
    float* properties
) { 
    // Injection point for ray sampling logic
    // SAMPLE_RAY
    struct Ray newRay;
    newRay.origin = hitPoint + ray.direction * 0.01f;
    newRay.direction = ray.direction;
    newRay.prev_phase_id = ray.prev_phase_id;
    newRay.phase_id = ray.phase_id;
    newRay.flags = ray.flags;
    newRay.property_shift = ray.property_shift;
    newRay.payload = ray.payload;
    return newRay; // Placeholder for actual ray generation logic
}

float4 sampleColor(
    struct HitRecord hitRecord,
    struct Geometry geometry,
    float4 color,
    uint seed,
    float* properties
) {
    // Injection point for color sampling logic
    // SAMPLE_COLOR
    return color; // Placeholder for actual shading logic
}

const int maxBounces = 8/* MAX_BOUNCE*/; // Maximum number of bounces for path tracing

float saturate(float x) {
    return clamp(x, 0.0f, 1.0f);
}

bool isLightVisible(
    float3 origin,
    float3 lightPoint,
    uint lightIndex,
    uint currentGeometryIndex,
    struct Geometry* geometries,
    uint geometryCount
) {
    float3 toLight = lightPoint - origin;
    float distanceToLight = length(toLight);
    if (distanceToLight <= 0.001f)
        return true;

    struct Ray shadowRay;
    shadowRay.origin = origin + normalize(toLight) * 0.02f;
    shadowRay.direction = normalize(toLight);
    shadowRay.prev_phase_id = 0;
    shadowRay.phase_id = 0;
    shadowRay.flags = 0;
    shadowRay.property_shift = 0;
    shadowRay.payload = (float4)(0.0f, 0.0f, 0.0f, 0.0f);

    float3 hitPoint[1];
    for (uint i = 0; i < geometryCount; i++) {
        if (i == lightIndex || i == currentGeometryIndex)
            continue;

        if (intersect(shadowRay, geometries[i], hitPoint)) {
            float occluderDistance = length(hitPoint[0] - shadowRay.origin);
            if (occluderDistance < distanceToLight - 0.04f)
                return false;
        }
    }
    return true;
}

float lightGuidanceScore(
    struct Ray candidateRay,
    float3 hitPoint,
    struct Geometry geometry,
    uint lightIndex,
    uint currentGeometryIndex,
    struct Geometry* geometries,
    uint geometryCount
) {
    float3 lightPoint = (float3)(
        geometries[lightIndex].transform[3],
        geometries[lightIndex].transform[7],
        geometries[lightIndex].transform[11]
    );
    float3 toLight = lightPoint - candidateRay.origin;
    float distanceSquared = max(dot(toLight, toLight), 0.0001f);
    float3 lightDirection = normalize(toLight);

    float3 normal = computeNormal(hitPoint, geometry);
    if (dot(normal, candidateRay.direction) < 0.0f)
        normal *= -1.0f;

    float surfaceTerm = saturate(dot(normal, lightDirection));
    float directionTerm = 0.15f + 0.85f * saturate(dot(candidateRay.direction, lightDirection));
    float attenuation = 1.0f / (1.0f + distanceSquared * 0.05f);
    return surfaceTerm * directionTerm * attenuation;
}

uint traceRay(
    struct Ray ray,
    struct Geometry* geometries,
    uint geometryCount,
    uint* lights,
    uint lightCount,
    float* properties,
    uint seed,
    struct HitRecord* hitRecords
) {
    for (uint i = 0; i < maxBounces; i++) {
        seed = rehash(seed, i);
        uint geometryIndex = -1;
        float dst = 1e5;
        float3 minHitPoint[1];
        float3 hitPoint[1];
        for (uint j = 0; j < geometryCount; j++)
            if (intersect(ray, geometries[j], hitPoint) && dst > length(hitPoint[0] - ray.origin)) {
                dst = length(hitPoint[0] - ray.origin); // Update distance to hit point
                geometryIndex = j;
                minHitPoint[0] = hitPoint[0];
            }

        if (geometryIndex == -1) {
            return i; // No intersection, return number of bounces
        }
        struct Geometry geometry = geometries[geometryIndex];
        bool disableGuidance = (ray.flags & 1) != 0;
        uint candidateCount = !disableGuidance && lightCount > 0 ? 2 : 1;
        uint selectedLight = lightCount > 0 ? lights[seed % lightCount] : 0;
        struct Ray newRay = sampleRay(minHitPoint[0], geometry, ray, seed, properties);
        float bestScore = !disableGuidance && lightCount > 0
                ? lightGuidanceScore(newRay, minHitPoint[0], geometry, selectedLight, geometryIndex, geometries, geometryCount)
                : 1.0f;

        if (!disableGuidance) {
            for (uint probe = 1; probe < candidateCount; probe++) {
                uint candidateSeed = rehash(seed, probe);
                struct Ray candidateRay = sampleRay(minHitPoint[0], geometry, ray, candidateSeed, properties);
                float candidateScore = lightCount > 0
                    ? lightGuidanceScore(candidateRay, minHitPoint[0], geometry, selectedLight, geometryIndex, geometries, geometryCount)
                    : 1.0f;

                if (candidateScore > bestScore) {
                    bestScore = candidateScore;
                    newRay = candidateRay;
                }
            }

            float3 lightPoint = (float3)(
                geometries[selectedLight].transform[3],
                geometries[selectedLight].transform[7],
                geometries[selectedLight].transform[11]
            );
            if (!isLightVisible(newRay.origin, lightPoint, selectedLight, geometryIndex, geometries, geometryCount)) {
                newRay = sampleRay(minHitPoint[0], geometry, ray, rehash(seed, candidateCount + 1), properties);
                candidateCount = 1;
            }
        }

        ray = newRay; // Update ray for next iteration
        struct HitRecord hitRecord;
        hitRecord.point = minHitPoint[0];
        hitRecord.ray = ray;
        hitRecord.geometry_id = geometryIndex;
        hitRecord.force = 1.0f / sqrt((float)candidateCount);
        hitRecords[i] = hitRecord; // Store hit record
    }
    return maxBounces; // Return max bounces if all intersections are valid
}

__kernel void render(
    __global struct Geometry* geometries,
    uint geometryCount,
    __global uint* lights,
    uint lightCount,
    __global float* properties,
    __global float* image,
    uint seed,

    float16 transform,
    float fov,
    int samples,
    float4 backgroundColor
) {
    int2 pixel = (int2)(get_global_id(0), get_global_id(1));
    seed = rehash(seed, pixel.x);
    seed = rehash(seed, pixel.y);
    float size = min(get_global_size(0), get_global_size(1));
    float2 uv = (float2)(
        ((float)pixel.x + (float)(seed & 0xFF) / 0xFF - 0.5f * (1 + get_global_size(0))) / size,
        ((float)pixel.y + (float)((seed >> 8) & 0xFF) / 0xFF - 0.5f * (1 + get_global_size(1))) / size
    );
    seed = rehash(seed, get_global_size(0));
    seed = rehash(seed, get_global_size(1));

    float3 rayDirection = (float3)(
        sin(uv.x * fov) * cos(uv.y * fov),
        sin(uv.y * fov),
        cos(uv.x * fov) * cos(uv.y * fov)
    );
    float4 dir = mul(transform, rayDirection, 0.0f);
    rayDirection = normalize(rayDirection); // Normalize direction vector
    struct Ray ray;
    ray.origin = (float3)(
        transform[3],
        transform[7],
        transform[11]
    ); // Camera position
    ray.direction = rayDirection; // Ray direction
    ray.prev_phase_id = 0;
    ray.phase_id = 0;
    ray.flags = 0;
    ray.property_shift = 0;
    ray.payload = (float4)(0.0f, 0.0f, 0.0f, 0.0f);
    __local struct HitRecord hitRecords[maxBounces]; // Array to store hit records
    uint bounces = traceRay(ray, geometries, geometryCount, lights, lightCount, properties, seed, hitRecords); // Trace path

    seed = rehash(seed, bounces);
    float4 color = backgroundColor;
    for (int i = bounces - 1; i >= 0; i--)
        color = sampleColor(
            hitRecords[i], 
            geometries[hitRecords[i].geometry_id], 
            (float4)(color.xyz * hitRecords[i].force, color.w),
            rehash(seed, i),
            properties
        );
    color /= samples;
    int pixelIndex = (pixel.x + pixel.y * get_global_size(0)) * 4;
    image[pixelIndex] += color.x;
    image[pixelIndex + 1] += color.y;
    image[pixelIndex + 2] += color.z;
    image[pixelIndex + 3] += color.w;
}

__kernel void clear(
    __global float* image
) {
    int3 pixel = (int3)(get_global_id(0), get_global_id(1), get_global_id(2));
    image[(pixel.x + pixel.y * get_global_size(0)) * 4 + pixel.z] = 0.0f;
}

__kernel void draw(
    __global float* data,
    __write_only image2d_t image,
    float exposure
) {
    int2 pixel = (int2)(get_global_id(0), get_global_id(1));
    int pixelIndex = (pixel.x + (get_global_size(1) - (1 + pixel.y)) * get_global_size(0)) * 4;
    write_imageui(image, pixel, (uint4)(
        clamp(data[pixelIndex] * exposure, 0.0f, 1.0f) * 255,
        clamp(data[pixelIndex + 1] * exposure, 0.0f, 1.0f) * 255,
        clamp(data[pixelIndex + 2] * exposure, 0.0f, 1.0f) * 255,
        clamp(data[pixelIndex + 3] * exposure, 0.0f, 1.0f) * 255
    ));
}
