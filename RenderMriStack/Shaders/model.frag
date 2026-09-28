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
uniform float curSlice;     // The selected slice
uniform float mode;         // 0: Normal rendering (color), 1: texture pos (when hit)

in vec3 FragPos;
out vec4 FragColor;
inout float gl_FragDepth ;

float getVoxel(ivec3 pos)
{
    //return 1.0;
   
    pos = ivec3(
        clamp(pos.x, 0, size.x - 1), 
        clamp(pos.y, 0, size.y - 1), 
        clamp(pos.z, 0, size.z -1)
    );
    
    //if (pos.x > size.x / 2) return 0.0;
    return texelFetch(texture0, ivec2( 
        (pos.z % int(size.w)) * size.x + pos.x, 
        (pos.z / int(size.w)) * size.y + pos.y), 0
    ).r;
    

    vec3 p = vec3(pos) * 2.0 / vec3(size) - 1.0;
    return step(length(p), 0.8);
}

const int KERNELSIZE = 3;

TraverseResult traverse(in vec3 p0, in vec3 p1) {
    vec3 rd = p1 - p0;
    vec3 p = floor(p0);
    vec3 stp = sign(rd);
	vec3 delta = min(stp / rd, 1.0);
    vec3 t_max = abs((p + max(stp, vec3(0.0)) - p0) / rd);
    TraverseResult result;
    result.intensity = 0;
    
    for (int i = 0; i < 1000; ++i) {
        float c = getVoxel(ivec3(p));
        if (c != 0) {
            result.intensity = smoothstep(density.width, 0, abs(c - density.center));
            if (result.intensity > 0.8) {
                vec3 n = vec3(0);
                for (int dz = -KERNELSIZE; dz <= KERNELSIZE; dz++)
                    for (int dy = -KERNELSIZE; dy <= KERNELSIZE; dy++)
                        for (int dx = -KERNELSIZE; dx <= KERNELSIZE; dx++) {
                            vec3 v = vec3(dx, dy, dz);
                            float len = length(v);
                            float e = smoothstep(KERNELSIZE, 0, len);
                            float f = getVoxel(ivec3(p) + ivec3(dx, dy, dz));
                            float g = smoothstep(density.width, 0, abs(f - density.center));
                            n += vec3(dx, dy, dz) * size.xyz / physicalSize * g * e;
                        }
                result.normal = -normalize(n);
                result.voxelpos = p;
                break;
            }
        }

        float next_t = min(t_max.x, t_max.y);
        if (next_t > 1.0) break;
        
        if (t_max.x < t_max.y) {
            if(t_max.x < t_max.z) {
                p.x += stp.x;
                t_max.x += delta.x;
            } else {
                p.z += stp.z;
                t_max.z += delta.z;
            }
        } else {
            if(t_max.y < t_max.z) {
                p.y += stp.y;
                t_max.y += delta.y;
            } else {
                p.z += stp.z;
                t_max.z += delta.z;
            }
        }
    }
    return result;
}

TraverseResult render(in vec3 ro, in vec3 rd) {
    vec3 boxMin = physicalSize * -0.5 - ro;
    vec3 boxMax = physicalSize * 0.5 - ro;    
    
    // Calculate intersection (in & out) with the cube
    vec3 k1 = boxMin / rd;
    vec3 k2 = boxMax / rd;
    vec3 kmin = vec3(min(k1.x, k2.x), min(k1.y, k2.y), min(k1.z, k2.z));
    vec3 kmax = vec3(max(k1.x, k2.x), max(k1.y, k2.y), max(k1.z, k2.z));
    float tmin = max(0.0, max(kmin.x, max(kmin.y, kmin.z)));
    float tmax = max(0.0, min(kmax.x, min(kmax.y, kmax.z)));
    return traverse(
        (tmin * rd - boxMin) * size.xyz / (boxMax - boxMin), 
        (tmax * rd - boxMin) * size.xyz / (boxMax - boxMin)
    );
}

void main() {
    vec3 rd = normalize(FragPos - from);
    vec3 ro = from;
    TraverseResult r = render(ro, rd);
    vec3 p = (r.voxelpos / size.xyz - 0.5) * physicalSize ;
    vec3 light = vec3(5, 8, 10);

    // ambient
    vec3 ambient = vec3(0.1);
        
    //diffuse 
    vec3 lightDir = normalize(light - p);
    float diff = max(dot(r.normal, lightDir), 0.3);

    vec3 color = abs(r.voxelpos.z - curSlice) < 0.5  ? vec3(0, 0, 1) : (r.normal * 0.5 + 0.5);
    vec3 diffuse = color * diff;

    //specular
    vec3 reflectDir = reflect(-lightDir, r.normal);
    float spec = pow(max(dot(-rd, reflectDir), 0.0), 30.0);
    vec3 specular = vec3(1) * spec;

    vec3 result = (vec3(ivec3(clamp(ambient + diffuse + specular, 0., 1.) * 256.0)) + r.voxelpos / 256.0) / 256.0;

    if (mode < 0.5) {
        FragColor = vec4(result, r.intensity);
    }
    else
    {
        if (r.intensity > 0.0) {
            ivec3 cubeSize = ivec3(size);
            int a = clamp(int(r.voxelpos.x + 0.5), 0, cubeSize.x - 1) +
                    clamp(int(r.voxelpos.y + 0.5), 0, cubeSize.y - 1) * cubeSize.x +
                    clamp(int(r.voxelpos.z + 0.5), 0, cubeSize.z - 1) * cubeSize.x * cubeSize.y;
            FragColor = vec4(
                    a & 255, 
                    (a >> 8) & 255, 
                    (a >> 16) & 255,
                    (a >> 24) & 255
            ) / 255.0;
            FragColor.w += 0.004;  // Add a small bias (> 1/255) to differ from actual 0 (= not hit).
        }
        else {
            FragColor = vec4(0);   // Not hit
        }
    }

    float dist = clamp(distance(p, from), 0., 1024.);
    const float near = 0.01;
    const float far = 100.0;
    //if (r.intensity > 0.01) gl_FragDepth = 1.0 * clamp(1.0 - (dist - near) * 2.0 / (far - near), -1., 1.);
}