Shader "Triniti/Scene/COL_LM_VL" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("MainTex(RGB)", 2D) = "" {}
 _LightMap ("Lightmap (RGB)", 2D) = "white" {}
}
	SubShader {
		LOD 190
		Tags { "Queue"="Geometry+1" "RenderType"="Opaque" "Reflection"="RenderReflectionOpaque" }

		Pass {
			Lighting On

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
				float3 normal : NORMAL;
				float2 texcoord : TEXCOORD0;
				float2 texcoord1 : TEXCOORD1;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float3 vlight : TEXCOORD0;
				float2 uv0 : TEXCOORD1;
				float2 uv1 : TEXCOORD2;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				float3 worldNormal = mul((float3x3)unity_ObjectToWorld, normalize(v.normal));
				float3 lightPosWorld = mul(unity_CameraToWorld, unity_LightPosition[0] * float4(1.0, 1.0, -1.0, 1.0)).xyz;
				float3 toLight0 = lightPosWorld - worldPos;
				float atten = 1.0 / (1.0 + dot(toLight0, toLight0) * unity_LightAtten[0].z);
				float ndotl = saturate(dot(worldNormal, normalize(toLight0)));
				o.vlight = unity_LightColor[0].rgb * (ndotl * atten);
				o.uv0 = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.uv1 = TRANSFORM_TEX(v.texcoord1, _LightMap);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv0) * _Color;
				c.rgb *= (1.0 + i.vlight * 2.0);
				return c * tex2D(_LightMap, i.uv1);
			}
			ENDCG
		}
	}
}
