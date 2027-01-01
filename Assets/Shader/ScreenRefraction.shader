Shader "Triniti/Particle/ScreenRefraction" {
Properties {
 _MainTex ("MainTex", 2D) = "white" {}
 _NoiseTex ("NoiseTex", 2D) = "white" {}
 _Amplitude ("Amplitude", Range(0,2)) = 0
 _Offset ("Offset", Range(0,1)) = 0
}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "Reflection"="LaserScope" }

		Pass {
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _NoiseTex;
			sampler2D _ScreenImage;
			float _Amplitude;

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float4 screenPos : TEXCOORD0;
				float2 uv : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.screenPos = ComputeScreenPos(o.pos);
				o.uv = (v.texcoord.xy - 0.5) * (_Amplitude * 4.0 + 1.0) + 0.5;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float2 uvScreen = i.screenPos.xy / i.screenPos.w;
				fixed4 n = tex2D(_NoiseTex, i.uv);
				float off = dot(n.rgb * n.a, float3(0.0, 0.0, 0.1)) * _Amplitude;
				return tex2D(_ScreenImage, uvScreen + off);
			}
			ENDCG
		}
	}
	Fallback Off
}
