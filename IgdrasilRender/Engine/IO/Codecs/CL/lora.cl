void __attribute__((always_inline)) atomic_add_f(volatile global float* addr, const float val) {
    union {
        uint  u32;
        float f32;
    } next, expected, current;
    current.f32 = *addr;
    do {
        next.f32 = (expected.f32=current.f32)+val; // ...*val for atomic_mul_f()
        current.u32 = atomic_cmpxchg((volatile global uint*)addr, expected.u32, next.u32);
    } while(current.u32!=expected.u32);
}

__kernel void toYUVA(
    __read_only image2d_t src,
    __global float* dst
) {
    int2 coord = (int2)(get_global_id(0), get_global_id(1));
    uint4 pixel = read_imageui(src, coord);
    
    int i = (coord.x + coord.y * get_global_size(0)) * 4;
    float4 color = (float4)(pixel.x, pixel.y, pixel.z, pixel.w) / 255.0f;
    dst[i] = 0.2126f * color.x + 0.7152f * color.y + 0.0722f * color.z;
    dst[i + 1] = ((color.z - dst[i]) / 0.9278f + 1.0f) * 0.5f;
    dst[i + 2] = ((color.x - dst[i]) / 0.7874f + 1.0f) * 0.5f;
    dst[i + 3] = color.w;
}


__kernel void fromYUVA(
    __global float* src,
    __write_only image2d_t dst
) {
    int2 coord = (int2)(get_global_id(0), get_global_id(1));
    int i = (coord.x + coord.y * get_global_size(0)) * 4;

    float l = src[i];
    float u = (src[i + 1] * 2.0f - 1.0f) * 0.9278f;
    float v = (src[i + 2] * 2.0f - 1.0f) * 0.7874f;
    
    float r = l + v;
    float g = l - (0.2126f * v + 0.0722f * u) / 0.7152f;
    float b = l + u;
    write_imageui(dst, coord, (uint4)(
        clamp(r, 0.0f, 1.0f) * 255.0f,
        clamp(g, 0.0f, 1.0f) * 255.0f,
        clamp(b, 0.0f, 1.0f) * 255.0f,
        clamp(src[i + 3], 0.0f, 1.0f) * 255.0f
    ));
}

float compute_force(float x, float size) {
    float x2 = 0.5 * x * x;
    return 2 / (1 + x2) - 1;
}

__kernel void matmul_clamped(
    __global float* m1,
    __global float* m2,
    __global float* factors,
    __global float* dst,
    uint depth,
    float min,
    float max,
) {
    int2 coord = (int2)(get_global_id(0), get_global_id(1));
    uint i = coord.x + coord.y * get_global_size(0);
    
    float sum = 0.0f;
    for (uint j = 0; j < depth; j++) {
        sum += m1[coord.x + j * get_global_size(0)] * m2[j + coord.y * depth] * factors[j];
    }
    
    dst[i] = clamp(sum / count, min, max);
}

__kernel void subtract(
    __global float* m1,
    __global float* m2,
    __global float* dst
) {
    int i = get_global_id(0);
    dst[i] = m1[i] - m2[i];
}


__kernel void compute_correction(
    __global float* m1,
    __global float* m2,
    __global float* factors,
    __global float* error,
    float scale,
    int index,
    int size
) {
    int3 coord = (int3)(get_global_id(0), get_global_id(1), get_global_id(2));
    uint i = coord.x + coord.y * get_global_size(0);
    uint m1_i = coord.x + coord.z * get_global_size(0);
    uint m2_i = coord.z + coord.y * get_global_size(2);
    float m1_value = m1[m1_i];
    float m2_value = m2[m2_i];
    float corr = error[i] * scale;
    m1[m1_i] = clamp(m1_value + m2_value * corr * factors[coord.z], -1.0f, 1.0f);
    m2[m2_i] = clamp(m2_value + m1_value * corr * factors[coord.z], -1.0f, 1.0f);
    factors[coord.z] = clamp(factors[coord.z] + m2_value * m1_value * corr, -1.0f, 1.0f);
}





