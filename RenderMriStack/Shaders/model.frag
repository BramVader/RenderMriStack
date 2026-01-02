#version 330 core

struct Density {
    float center;
    float width;
};

struct TraverseResult {
    vec3 pos;
    vec3 normal;
    float intensity;
};

uniform vec3 size;          // size of the voxel texture
uniform sampler2D texture0; // Texture containing all slice bitmaps
uniform vec3 from;          // Camera from position
uniform Density density;    // The density to highlight

in vec3 FragPos;
out vec4 FragColor;

float getVoxel(ivec3 pos)
{
    pos = ivec3(
        clamp(pos.x, 0, size.x), 
        clamp(pos.y, 0, size.y), 
        clamp(pos.z, 0, size.z)
    );
    
    //if (pos.x > size.x / 2) return 0.0;
    return texelFetch(texture0, ivec2( 
        (pos.z % 9) * size.x + pos.x, 
        (pos.z / 9) * size.y + pos.y), 0
    ).r;

    vec3 p = vec3(pos) * 2.0 / vec3(size) - 1.0;

    bool px = pos.x == 2 || pos.x == size.x - 3;
    bool py = pos.y == 2 || pos.y == size.y - 3;
    bool pz = pos.z == 2 || pos.z == size.z - 3;
    return
        length(p) < 0.8 ||
        ((px || py) && pz) ||
        ((py || pz) && px) ||
        ((pz || px) && py)
        ? 1.0 : 0.0;
}

const int KERNELSIZE = 3;

TraverseResult traverse(vec3 p0, vec3 p1) {
    vec3 rd = p1 - p0;
    vec3 p = floor(p0);
    vec3 stp = sign(rd);
	vec3 delta = min(stp / rd, 1.0);
    vec3 t_max = abs((p + max(stp, vec3(0.0)) - p0) / rd);
    TraverseResult result;
    result.intensity = 0;
    
    float side = 0.;
    vec4 f = vec4(0);
    for (int i = 0; i < 1000; ++i) {
        float c = getVoxel(ivec3(p));
        result.intensity = smoothstep(density.width, 0, abs(c - density.center));
        if (result.intensity > 0.5)
        {
            vec3 n = vec3(0);
            for (int dz = -KERNELSIZE; dz <= KERNELSIZE; dz++)
                for (int dy = -KERNELSIZE; dy <= KERNELSIZE; dy++)
                    for (int dx = -KERNELSIZE; dx <= KERNELSIZE; dx++)
                    {
                        vec3 v = vec3(dx, dy, dz);
                        float len = length(v);
                        float e = smoothstep(KERNELSIZE, 0, len);
                        float f = getVoxel(ivec3(p) + ivec3(dx, dy, dz));
                        float g = smoothstep(density.width, 0, abs(f - density.center));
                        n += vec3(dx, dy, dz) * g;
                    }
            result.normal = normalize(n);
            result.pos = vec3(0); // Not yet calculated
            break;
        }
        if (f.w > 2.0)
            break;

        float next_t = min(t_max.x, t_max.y);
        if (next_t > 1.0) break;
        
        if (t_max.x < t_max.y) {
            if(t_max.x < t_max.z) {
                p.x += stp.x;
                t_max.x += delta.x;
                side = 0.;
            } else {
                p.z += stp.z;
                t_max.z += delta.z;
                side = 2.;
            }
        } else {
            if(t_max.y < t_max.z) {
                p.y += stp.y;
                t_max.y += delta.y;
                side = 1.;
            } else {
                p.z += stp.z;
                t_max.z += delta.z;
                side = 2.;
            }
        }
    }
    return result;
}

// Returns rgba 
TraverseResult render(in vec3 ro, in vec3 rd, in vec3 boxMin, in vec3 boxMax)
{
    boxMin -= ro;
    boxMax -= ro;

    // Calculate intersection (in & out) with the cube
    vec3 k1 = boxMin / rd;
    vec3 k2 = boxMax / rd;
    vec3 kmin = vec3(min(k1.x, k2.x), min(k1.y, k2.y), min(k1.z, k2.z));
    vec3 kmax = vec3(max(k1.x, k2.x), max(k1.y, k2.y), max(k1.z, k2.z));
    float tmin = max(0.0, max(kmin.x, max(kmin.y, kmin.z)));
    float tmax = max(0.0, min(kmax.x, min(kmax.y, kmax.z)));
    return traverse(
        (tmin * rd - boxMin) * size / (boxMax - boxMin), 
        (tmax * rd - boxMin) * size / (boxMax - boxMin)
    );
}

void main()
{
    vec3 rd = normalize(FragPos - from);
    vec3 ro = from;
    TraverseResult r = render(ro, rd, vec3(-.5), vec3(.5));
    FragColor = vec4(r.normal * 0.5 + 0.5, r.intensity);
}