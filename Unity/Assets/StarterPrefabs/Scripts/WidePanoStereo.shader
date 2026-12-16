Shader "Hidden/WidePanoStereo"
{
    Properties { _MainTex ("", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            samplerCUBE _CubeL, _CubeR;
            float4x4 _CamRot;
            float _HalfFov, _Aspect, _D;
            int _Proj;   // 0 cylindrical, 1 panini
            int _Out;    // 0 SBS, 1 TB, 2 Left, 3 Right, 4 Anaglyph

            float3 RayFor(float2 uv)
            {
                float2 n = uv * 2 - 1;
                float phi, yc;
                if (_Proj == 0)
                {
                    phi = n.x * _HalfFov;
                    yc  = n.y * _HalfFov / _Aspect;
                }
                else
                {
                    float d = _D;
                    float xmax = (d + 1) * sin(_HalfFov) / (d + cos(_HalfFov));
                    float X = n.x * xmax;
                    float Y = n.y * xmax / _Aspect;
                    float k = X / (d + 1);
                    float c = (-d * k * k + sqrt(1 + k * k * (1 - d * d))) / (k * k + 1);
                    float s = k * (d + c);
                    phi = atan2(s, c);
                    yc  = Y * (d + c) / (d + 1);
                }
                return float3(sin(phi), yc, cos(phi));
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                int eye = 0;
                if (_Out == 0) { eye = uv.x >= 0.5; uv.x = eye ? (uv.x - 0.5) * 2 : uv.x * 2; }
                else if (_Out == 1) { eye = uv.y < 0.5; uv.y = eye ? uv.y * 2 : (uv.y - 0.5) * 2; }
                else if (_Out == 3) eye = 1;

                float3 dir = mul((float3x3)_CamRot, RayFor(uv));

                if (_Out == 4)
                {
                    fixed4 l = texCUBE(_CubeL, dir), r = texCUBE(_CubeR, dir);
                    return fixed4(l.r, r.g, r.b, 1);
                }
                return eye ? texCUBE(_CubeR, dir) : texCUBE(_CubeL, dir);
            }
            ENDCG
        }
    }
}
