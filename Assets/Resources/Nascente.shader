Shader "Aurora/Nascente" {
SubShader{
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Dados {float4 pos:SV_POSITION;float2 agua:TEXCOORD0;};
 Dados vert(float3 p:POSITION){
    Dados o;o.pos=TransformObjectToHClip(p);
    o.agua=mul((float3x3)GetObjectToWorldMatrix(),p).xz;return o;
 }
 float4 frag(Dados i):SV_Target{
    float t=_Time.y;
    float2 p=i.agua;
    float raio=length(p);
    float r=length(abs(p)-float2(.98,.98));
    float cruz=sin(15*p.x+t*2.1+sin(p.y*6))+cos(13*p.y-t*2.3+sin(9*p.x+t));
    float onda=sin(r*39-t*9+cruz*.16);
    float espuma=pow(saturate(onda),6)*exp(-r*2.75);
    float reflexo=pow(saturate(cruz*.5),8);
    float3 cor=lerp(float3(.015,.135,.19),float3(.035,.415,.47),.54+.26*cruz);
    cor+=float3(.33,.59,.61)*(espuma+reflexo*.48+smoothstep(1.73,1.86,raio)*.45);
    cor+=float3(.56,.79,.81)*exp(-r*12)*(.9+.27*cruz);
    return float4(cor,1);
 }
 ENDHLSL
 }
}
}
