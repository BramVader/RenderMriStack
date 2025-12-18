#version 330 core
//The material is a collection of some values that we talked about in the last tutorial,
//some crucial elements to the phong model.
struct Material {
    vec3 ambient;
    vec3 diffuse;
    vec3 specular;

    float shininess; //Shininess is the power the specular light is raised to
};
//The light contains all the values from the light source, how the ambient diffuse and specular values are from the light source.
//This is technically what we were using in the last episode as we were only applying the phong model directly to the light.
struct Light {
    vec3 position;

    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
};
//We create the light and the material struct as uniforms.
uniform Light light;
uniform Material material;
//uniform ivec3 Size;
ivec3 Size = ivec3(400, 400, 76);
uniform sampler2D texture0;

//We still need the view position.
uniform vec3 viewPos;

out vec4 FragColor;

in vec3 Normal;
in vec3 FragPos;

float getVoxel(ivec3 pos)
{
    pos = ivec3(
        clamp(pos.x, 0, Size.x), 
        clamp(pos.y, 0, Size.y), 
        clamp(pos.z, 0, Size.z)
    );
    return texelFetch(texture0, ivec2( 
        (pos.z % 9) * Size.x + pos.x, 
        (pos.z / 9) * Size.y + pos.y), 0
    ).r;

    vec3 p = vec3(pos) * 2.0 / vec3(Size) - 1.0;

    bool px = pos.x == 2 || pos.x == Size.x - 3;
    bool py = pos.y == 2 || pos.y == Size.y - 3;
    bool pz = pos.z == 2 || pos.z == Size.z - 3;
    return
        length(p) < 0.8 ||
        ((px || py) && pz) ||
        ((py || pz) && px) ||
        ((pz || px) && py)
        ? 1.0 : 0.0;
}


vec2 traverse(vec3 p0, vec3 p1) {
    vec3 rd = p1 - p0;
    vec3 p = floor(p0);
    vec3 rdinv = 1.0 / rd;
    vec3 stp = sign(rd);
	vec3 delta = min(rdinv * stp, 1.0);
    vec3 t_max = abs((p + max(stp, vec3(0.0)) - p0) * rdinv);
    
    float side = 0.;
    for (int i = 0; i < 1000; ++i) {
        if (getVoxel(ivec3(p)) > 0.5)
            return vec2(1.0, side);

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
    return vec2(0.0);
}

vec2 render(in vec3 ro, in vec3 rd, in vec3 boxMin, in vec3 boxMax)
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
    if (tmin > tmax) return vec2(0.);
    return traverse(
        (tmin * rd - boxMin) * Size / (boxMax - boxMin), 
        (tmax * rd - boxMin) * Size / (boxMax - boxMin)
    );
}

vec3 renderTexture(in vec3 ro, in vec3 rd, in vec3 boxMin, in vec3 boxMax)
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
    if (tmin > tmax) return vec3(0.);

    vec3 pos = (tmin * rd - boxMin) + 0.5; // [0..1]
    int plane = 
        pos.x > pos.y && pos.x > pos.z ? 0 :
        pos.y > pos.z ? 1 : 
        2;
    vec2 tcoord =
        plane == 0 ? pos.yz :
        plane == 1 ? pos.xz :
        pos.xy;
    return vec3(texture(texture0, tcoord).r);
}

void main()
{
    vec3 rd = normalize(FragPos - viewPos);
    vec3 ro = viewPos;
    vec2 res = render(ro, rd, vec3(-0.5), vec3(0.5));

    vec3 norm =
        res.y == 0. ? vec3(1, 0, 0) :
        res.y == 1. ? vec3(0, 1, 0) :
                      vec3(0, 0, 1);

    //diffuse 
    vec3 lightDir = normalize(light.position - FragPos);
    float diff = max(dot(norm, lightDir), 0.3);

    vec3 col = abs(norm);
    vec3 diffuse = diff * col * res.x; 

    //specular
    vec3 viewDir = normalize(viewPos - FragPos);
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), material.shininess);
    vec3 specular = spec * material.specular;

    vec3 result = diffuse + specular;
    FragColor = vec4(result, res.x);
}