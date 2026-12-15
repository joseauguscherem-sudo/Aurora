Shader "Aurora/Fulgor" {
Properties { _Color ("Tint",Color)=(1,1,1,1) }
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
 ZWrite Off Cull Off Blend SrcAlpha One
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct app {float4 vertex:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR;};
 struct v2f {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR;};
 float4 _Color;
 v2f vert(app v){v2f o;o.pos=TransformObjectToHClip(v.vertex.xyz);o.uv=v.uv;o.color=v.color*_Color;return o;}
 float4 frag(v2f i):SV_Target{
    float f=saturate(1-abs(i.uv.y*2-1));
    float s=saturate(sin(i.uv.x*3.14159)*4);
    return float4(i.color.rgb*(.65+pow(f,7)*2.2),i.color.a*f*f*s);
 }
 ENDHLSL
 }
}
}
