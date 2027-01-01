Shader "Triniti/Scene/COL_LM" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("MainTex", 2D) = "" {}
 _LightMap ("Lightmap (RGB)", 2D) = "white" {}
}
	SubShader {
		Tags { "Queue"="Geometry" "RenderType"="Opaque" "Reflection"="RenderReflectionOpaque" }

		Pass {
			Fog { Mode Off }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			fixed4 _Color;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _LightMap;
			float4 _LightMap_ST;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv0 : TEXCOORD0;
				float2 uv1 : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv0 = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uv1 = TRANSFORM_TEX(v.texcoord1, _LightMap);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				return _Color * (tex2D(_MainTex, i.uv0) * tex2D(_LightMap, i.uv1));
			}
			ENDCG
		}
	}
}
