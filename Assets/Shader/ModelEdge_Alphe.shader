Shader "Triniti/Model/ModelEdge_Alphe" {
Properties {
 _MainTex ("Texture (RGBA)", 2D) = "white" {}
 _BlendTex ("Blend Texture (RGBA)", 2D) = "black" {}
 _Color ("Color", Color) = (1,1,1,1)
 _AtmoColor ("Atmosphere Color", Color) = (0.5,0.5,1,1)
 _Pow ("Edge Length", Range(0.5,8)) = 1
}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }

		Pass {
			Name "PLANETBASE"
			Tags { "Queue"="Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed4 _Color;
			fixed4 _AtmoColor;
			float _Pow;

			struct appdata_t {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float rim : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				float3 vn = normalize(mul((float3x3)UNITY_MATRIX_MV, normalize(v.normal)));
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.rim = pow(saturate((vn.x * vn.x + vn.y * vn.y) - (vn.z * vn.z * 0.5)), _Pow);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				return lerp(tex2D(_MainTex, i.uv) * _Color, _AtmoColor, i.rim);
			}
			ENDCG
		}
	}
}
