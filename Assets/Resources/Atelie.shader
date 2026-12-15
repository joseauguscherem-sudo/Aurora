Shader "Aurora/Atelie" {
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
 Pass {
 Cull Off ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Tonalidade;
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){V o;o.pos=TransformObjectToHClip(p);o.uv=uv;return o;}
 float rand2(float2 p){return frac(sin(dot(p,float2(12.9898,78.233)))*43758.5453);}
 float4 frag(V i):SV_Target{
    float2 p=(i.uv-.5)*float2(3.8,2.15);
    float d=length(p);
    float3 cor=float3(.026,.052,.086)+float3(.07,.12,.16)*exp(-3*d*d);
    cor+=_Tonalidade.rgb*(.3*exp(-10*dot(p,p))+.055*exp(-abs(p.y+.32)*7));
    float ang=atan2(p.y,p.x);
    float linha=abs(d-.521);
    float dupla=abs(d-.545);
    float rune=pow(.5+.5*cos(ang*80),10)*smoothstep(.532,.542,d)*(1-smoothstep(.544,.547,d));
    float traco=1-smoothstep(.00045,.0018,min(linha,dupla));
    cor+=float3(.58,.47,.3)*(.38*traco+.48*rune)*smoothstep(-.38,.08,p.y);
    float2 po=p*float2(24,16);
    po.y-=_Time.y*.3;
    float brilho=rand2(floor(po));
    cor+=float3(1,.82,.46)*smoothstep(.76,1,brilho)*exp(-530*dot(frac(po)-.5,frac(po)-.5));
    return float4(cor+.015*rand2(floor(i.pos.xy)),1);
 }
 ENDHLSL
 }
}
}

