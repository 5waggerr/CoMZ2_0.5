Shader "Toon/Basic" {
Properties {
 _Color ("Main Color", Color) = (0.5,0.5,0.5,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _ToonShade ("ToonShader Cubemap(RGB)", CUBE) = "" {}
}
	SubShader {
		Tags { "RenderType"="Opaque" }

		Pass {
			Name "BASE"
			Tags { "RenderType"="Opaque" }
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			samplerCUBE _ToonShade;
			fixed4 _Color;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 cubenormal : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.cubenormal = mul((float3x3)UNITY_MATRIX_MV, normalize(v.normal));
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 col = _Color * tex2D(_MainTex, i.uv);
				fixed4 cube = texCUBE(_ToonShade, i.cubenormal);
				return fixed4(2.0 * cube.rgb * col.rgb, col.a);
			}
			ENDCG
		}
	}
	Fallback "Mobile/VertexLit"
}
