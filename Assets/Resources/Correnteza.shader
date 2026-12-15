Shader "Aurora/Correnteza" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float nevoa:TEXCOORD1;};
 V vert(float3 p:POSITION){
    V o;o.uv=p.xz;o.pos=TransformObjectToHClip(p);o.nevoa=ComputeFogFactor(o.pos.z);return o;
 }
 half4 frag(V i):SV_Target{
   float x=i.uv.x,z=i.uv.y;
   float t=x-_Time.y*sign(z)*1.8;
   float d=abs(abs(z)-92-sin(x*3.14159265/92)*5*cos(x*.072));
   float f=sin(t*1.8+sin(z*6.4))+sin(7*z+cos(t*.9)+sin(t*2.1));
   float3 cor=lerp(float3(.045,.34,.46),float3(.2,.71,.71),saturate(d*.18+f*.11));
   cor+=.43*smoothstep(1.7,2,f)+.33*smoothstep(4.3,5.5,d+f*.32);
   return half4(MixFog(cor,i.nevoa),1);
 }
 ENDHLSL
 }
 }
}
