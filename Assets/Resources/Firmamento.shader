Shader "Aurora/Firmamento" {
Properties { _Horizonte("Horizonte",Color)=(.86,.84,.75,1) }
SubShader {
 Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Horizonte;
 float4 _Astro;
 struct V {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
 V vert(float4 p:POSITION){V o;o.pos=TransformObjectToHClip(p.xyz);o.dir=p.xyz;return o;}
 float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 float ruido(float2 p){
   float2 i=floor(p),u=frac(p);u=u*u*(3-2*u);
   return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);
 }
 float4 frag(V i):SV_Target{
    float3 d=normalize(i.dir);
    float h=saturate(d.y);
    float3 cor=lerp(_Horizonte.rgb,float3(.17,.43,.69),saturate(pow(h,.68)*1.28));
    float luz=saturate(dot(d,_Astro.xyz));
    cor+=float3(.48,.27,.09)*pow(luz,9)+float3(1,.83,.48)*smoothstep(.9986,.9993,luz);
    float2 uv=d.xz/(h+.12)*1.65+_Time.y*float2(.018,.005);
    float nuvem=ruido(uv)*.58+ruido(uv*2.3)*.26+ruido(uv*5.7)*.16;
    cor=lerp(cor,float3(1,.95,.86),smoothstep(.49,.77,nuvem)*smoothstep(.025,.21,h)*.82);
    float2 r=normalize(d.xz+float2(.00001,0));
    for(int b=0;b<3;b++){
       float2 c=r*(8+4*b)+17*b;
       float pico=ruido(c)*.13+ruido(c*3)*.052+ruido(c*10)*.018+.035-.046*b;
       float3 pedra=lerp(float3(.26,.39,.45),_Horizonte.rgb,.63-.15*b);
       pedra=lerp(pedra,float3(.96,.91,.85),smoothstep(.145,.17,h+ruido(c*16)*.03));
       if(d.y<pico)cor=lerp(_Horizonte.rgb,pedra,smoothstep(0,.052,h));
    }
    return float4(cor,1);
 }
 ENDHLSL
 }
}
}
