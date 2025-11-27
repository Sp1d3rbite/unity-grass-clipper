#ifndef CLIP_VOLUME_INCLUDED
#define CLIP_VOLUME_INCLUDED

#define MAX_SHAPES 32

float4x4 _ShapeInvMatrix[MAX_SHAPES];
float3   _ShapeParams[MAX_SHAPES]; 
int      _ShapeType[MAX_SHAPES];
int      _ShapeCount;

float sdSphere(float3 p, float r)
{
    return length(p) - r;
}

float sdBox(float3 p, float3 halfExtents)
{
    float3 q = abs(p) - halfExtents;
    return max(max(q.x, q.y), q.z);
}

float GetClipFade(float3 worldPos, float fadeRange)
{
    float fade = 1.0;

    for (int i = 0; i < _ShapeCount; i++)
    {
        float3 localPos = mul(_ShapeInvMatrix[i], float4(worldPos, 1)).xyz;
        float d = 0;

        // box
        if (_ShapeType[i] == 0)
            d = sdBox(localPos, _ShapeParams[i]);
        // sphere
        else
            d = sdSphere(localPos, _ShapeParams[i].x);

        float f = saturate((d + fadeRange) / fadeRange);
        fade = min(fade, f);
    }

    return fade;
}

inline void ApplyClipVolumeSDF(float3 worldPos, float fadeRange = 0.0)
{
    float fade = GetClipFade(worldPos, fadeRange);
    if (fade <= 0.0)
        clip(-1);
}


#endif