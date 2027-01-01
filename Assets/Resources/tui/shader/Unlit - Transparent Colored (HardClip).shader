Shader "Unlit/Transparent Colored (HardClip)" {
Properties {
 _MainTex ("Base (RGB), Alpha (A)", 2D) = "white" {}
 _Rect ("Screen Rect", Vector) = (-1,-1,0,0)
}
	SubShader {
		LOD 200
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }

		Pass {
			ZWrite Off
			Cull Off
			Fog { Mode Off }
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			Offset -1, -1

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _Rect;

			struct appdata_t {
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				fixed4 color : COLOR;
				float2 uv : TEXCOORD0;
				float4 clipRect : TEXCOORD1;
			};

			v2f vert(appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.color = v.color;
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				float4 sp = ComputeScreenPos(o.pos);
				float2 temp = (sp.xy / sp.w) * 2.0 - 1.0;
				o.clipRect = float4(temp.x - _Rect.x, _Rect.z - temp.x, temp.y - _Rect.y, _Rect.w - temp.y);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				clip(min(i.clipRect.x, i.clipRect.y));
				clip(min(i.clipRect.z, i.clipRect.w));
				return tex2D(_MainTex, i.uv) * i.color;
			}
			ENDCG
		}
	}
}
