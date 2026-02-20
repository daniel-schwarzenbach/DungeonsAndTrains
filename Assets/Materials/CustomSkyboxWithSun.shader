Shader "Custom/SkyboxWithSun"
{
    Properties
    {
        _MainTex ("Environment Texture", Cube) = "white" {}
        _SunDirection ("Sun Direction", Vector) = (0, 1, 0, 0)
        _SunColor ("Sun Color", Color) = (1, 0.95, 0.8, 1)
        _SunSize ("Sun Size", Range(0, 1)) = 0.04
        _SunIntensity ("Sun Intensity", Range(0, 10)) = 2
    }
    
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            
            samplerCUBE _MainTex;
            float3 _SunDirection;
            float4 _SunColor;
            float _SunSize;
            float _SunIntensity;
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 texcoord : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            
            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                return o;
            }
            
            half4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                // Sample the environment texture
                half4 envColor = texCUBE(_MainTex, i.texcoord);
                
                // Calculate sun
                float3 viewDir = normalize(i.texcoord);
                float sunDot = dot(viewDir, normalize(_SunDirection));
                float sun = pow(saturate(sunDot), 1.0 / _SunSize);
                
                // Add sun to environment
                half4 finalColor = envColor + _SunColor * sun * _SunIntensity;
                
                return finalColor;
            }
            ENDCG
        }
    }
}