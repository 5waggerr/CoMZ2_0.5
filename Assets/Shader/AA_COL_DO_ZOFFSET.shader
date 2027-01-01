Shader "Triniti/Particle/AA_COL_DO_ZOFFSET" {
Properties {
 _Color ("Main Color", Color) = (0.5,0.5,0.5,0.5)
 _MainTex ("Particle Texture", 2D) = "white" {}
 _ZOffset ("Z Offset", Float) = 0
}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }

		Pass {
			ZWrite Off
			Cull Off
			Fog { Color (0,0,0,0) }
			Blend SrcAlpha One

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			fixed4 _Color;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _ZOffset;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float4 vp = mul(UNITY_MATRIX_MV, v.vertex);
				vp.z += _ZOffset;
				o.pos = mul(UNITY_MATRIX_P, vp);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				return tex2D(_MainTex, i.uv) * _Color * 2.0;
			}
			ENDCG
		}
	}
}
