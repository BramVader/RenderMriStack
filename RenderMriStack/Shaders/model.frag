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
ivec3 Size = ivec3(32);

//We still need the view position.
uniform vec3 viewPos;

out vec4 FragColor;

in vec3 Normal;
in vec3 FragPos;

float getVoxel(ivec3 pos)
{
    vec3 p = vec3(pos) * 2.0 / vec3(Size) - 1.0;

    bool px = pos.x == 0 || pos.x == Size.x - 1;
    bool py = pos.y == 0 || pos.y == Size.y - 1;
    bool pz = pos.z == 0 || pos.z == Size.z - 1;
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
    // start at intersection of ray with initial cell
    vec3 t_max = abs((p + max(stp, vec3(0.0)) - p0) * rdinv);
    
    float side = 0.;
    for (int i = 0; i < 128; ++i) {
        if (getVoxel(ivec3(p)) > 0.5)
            return vec2(1.0, side);

        float next_t = min(t_max.x,t_max.y);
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

vec2 getIt(vec3 ro, vec3 rd, vec3 boxMin, vec3 boxMax)
{
    vec3 k1 = (boxMin - ro) / rd;
    vec3 k2 = (boxMax - ro) / rd;
    vec3 kmin = vec3(min(k1.x, k2.x), min(k1.y, k2.y), min(k1.z, k2.z));
    vec3 kmax = vec3(max(k1.x, k2.x), max(k1.y, k2.y), max(k1.z, k2.z));
    float tmin = max(0.0, max(kmin.x, max(kmin.y, kmin.z)));
    float tmax = max(0.0, min(kmax.x, min(kmax.y, kmax.z)));
    return traverse(
        (ro + tmin * rd - boxMin) * Size / (boxMax - boxMin), 
        (ro + tmax * rd - boxMin) * Size / (boxMax - boxMin)
    );
}

void main()
{
    vec3 rd = normalize(FragPos - viewPos);
    vec3 ro = viewPos;
    vec2 col = getIt(ro, rd, vec3(-0.5), vec3(0.5));

    //ambient
    vec3 ambient = light.ambient * material.ambient; //Remember to use the material here.

    //diffuse 
    vec3 norm = normalize(Normal);
    vec3 lightDir = normalize(light.position - FragPos);
    float diff = max(dot(norm, lightDir), 0.3);

    vec3 difu = 
        col.y == 0. ? vec3(1, 0, 0) :
        col.y == 1. ? vec3(0, 1, 0) :
                      vec3(0, 0, 1);

    vec3 diffuse = /* light.diffuse * */ (diff * difu * col.x /* material.diffuse */); //Remember to use the material here.

    //specular
    vec3 viewDir = normalize(viewPos - FragPos);
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), material.shininess);
    vec3 specular = light.specular * (spec * material.specular); //Remember to use the material here.

    //Now the result sum has changed a bit, since we now set the objects color in each element, we now dont have to
    //multiply the light with the object here, instead we do it for each element seperatly. This allows much better control
    //over how each element is applied to different objects.
    vec3 result = ambient + diffuse + specular;
    FragColor = vec4(result, col.x);
}