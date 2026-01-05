#version 330 core

struct Density {
    float center;
    float width;
};

struct TraverseResult {
    vec3 voxelpos;
    vec3 normal;
    float intensity;
};


// Uniforms
uniform vec4 size;          // Size of the voxel texture (width (px), height(px), total nr slices, nr of slices per row)
uniform vec3 physicalSize;  // Physical size of the volume in mm
uniform sampler2D texture0; // Texture containing all slice bitmaps
uniform vec3 from;          // Camera from position
uniform Density density;    // The density to highlight
uniform float mode;         // 0: Rendering, 1: Distance to voxel
uniform vec3 curSlice;      // The selected slice in X, Y or Z direction

in vec3 FragPos;
out vec4 FragColor;

float getVoxel(ivec3 pos)
{
    return 1.0;

    pos = ivec3(
        clamp(pos.x, 0, size.x), 
        clamp(pos.y, 0, size.y), 
        clamp(pos.z, 0, size.z)
    );
    
    //if (pos.x > size.x / 2) return 0.0;
    return texelFetch(texture0, ivec2( 
        (pos.z % int(size.w)) * size.x + pos.x, 
        (pos.z / int(size.w)) * size.y + pos.y), 0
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

TraverseResult traverse(in vec3 p0, in vec3 p1, in bool calcNormal) {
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
        if (c != 0) {
            result.intensity = smoothstep(density.width, 0, abs(c - density.center));
            if (result.intensity > 0.8) {
                vec3 n = vec3(0);
                if (calcNormal) {
                    for (int dz = -KERNELSIZE; dz <= KERNELSIZE; dz++)
                        for (int dy = -KERNELSIZE; dy <= KERNELSIZE; dy++)
                            for (int dx = -KERNELSIZE; dx <= KERNELSIZE; dx++) {
                                vec3 v = vec3(dx, dy, dz);
                                float len = length(v);
                                float e = smoothstep(KERNELSIZE, 0, len);
                                float f = getVoxel(ivec3(p) + ivec3(dx, dy, dz));
                                float g = smoothstep(density.width, 0, abs(f - density.center));
                                n += vec3(dx, dy, dz) * size.xyz / physicalSize * g;
                            }
                    result.normal = -normalize(n);
                }
                result.voxelpos = p;
                break;
            }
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

TraverseResult render(in vec3 ro, in vec3 rd, in bool calcNormal) {
    vec3 boxMin = physicalSize * -0.5 - ro;
    vec3 boxMax = physicalSize * 0.5 - ro;    
    
    // Calculate intersection (in & out) with the cube
    vec3 k1 = boxMin / rd;
    vec3 k2 = boxMax / rd;
    vec3 kmin = vec3(min(k1.x, k2.x), min(k1.y, k2.y), min(k1.z, k2.z));
    vec3 kmax = vec3(max(k1.x, k2.x), max(k1.y, k2.y), max(k1.z, k2.z));
    float tmin = max(0.0, max(kmin.x, max(kmin.y, kmin.z)));
    float tmax = max(0.0, min(kmax.x, min(kmax.y, kmax.z)));
    TraverseResult result = traverse(
        (tmin * rd - boxMin) * size.xyz / (boxMax - boxMin), 
        (tmax * rd - boxMin) * size.xyz / (boxMax - boxMin),
        calcNormal
    );
    return result;
}

void main() {
    vec3 rd = normalize(FragPos - from);
    vec3 ro = from;
    TraverseResult r = render(ro, rd, mode < 0.5);
    vec3 p = (r.voxelpos / size.xyz - 0.5) * physicalSize ;
    if (mode < 0.5)         // Rendering
    {
        vec3 light = vec3(5, 8, 10);

        // ambient
        vec3 ambient = vec3(0.1);
        
        //diffuse 
        vec3 lightDir = normalize(light - p);
        float diff = max(dot(r.normal, lightDir), 0.3);

        vec3 color = abs(r.voxelpos.x - curSlice.x) < 0.5 || 
            abs(r.voxelpos.y - curSlice.y) < 0.5 || 
            abs(r.voxelpos.z - curSlice.z) < 0.5 ? vec3(0, 0, 1) : (r.normal * 0.5 + 0.5);
        vec3 diffuse = color * diff;

        //specular
        vec3 reflectDir = reflect(-lightDir, r.normal);
        float spec = pow(max(dot(-rd, reflectDir), 0.0), 30.0);
        vec3 specular = vec3(1) * spec;

        vec3 result = (vec3(ivec3(clamp(ambient + diffuse + specular, 0., 1.) * 256.0)) + r.voxelpos / 256.0) / 256.0;

        FragColor = vec4(result, r.intensity);
    }
    else            // Calculate distance
    {
        float dist = clamp(distance(p, from), 0., 1024.);
        int v = int(dist * 16384.0);
        int r = v & 255;
        int g = (v >> 8) & 255;
        int b = (v >> 16) & 255;
        FragColor = vec4(r / 255.0, g / 255.0, b / 255.0, 1.);
    }
    //FragColor += vec4(0.4, 0.6, 0.8, 0.5);
}