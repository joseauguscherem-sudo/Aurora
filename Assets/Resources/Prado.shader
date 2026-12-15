Shader "Aurora/Prado" {
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION;float3 cor:COLOR;float nevoa:TEXCOORD0;};
 V vert(float3 p:POSITION,float4 cor:COLOR){
   V o;
   float3 w=TransformObjectToWorld(p);
   w.x+=w.y*(.23*sin(w.x*.72+w.z*.4+_Time.y*2.2)+.09*sin(w.z+_Time.y*3.5));
   o.pos=TransformWorldToHClip(w);o.nevoa=ComputeFogFactor(o.pos.z);
   o.cor=cor.rgb*(.63+.44*saturate(w.y*3));return o;
 }
 half4 frag(V i):SV_Target{return half4(MixFog(i.cor,i.nevoa),1);}
 ENDHLSL
 }
}
}
