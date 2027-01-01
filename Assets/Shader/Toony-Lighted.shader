Shader "Toon/Lighted" {
Properties {
 _Color ("Main Color", Color) = (0.5,0.5,0.5,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Ramp ("Toon Ramp (RGB)", 2D) = "gray" {}
}
	SubShader {
		LOD 200
		Tags { "RenderType"="Opaque" }

		CGPROGRAM
		#pragma surface surf ToonRamp

		sampler2D _MainTex;
		sampler2D _Ramp;
		fixed4 _Color;

		struct Input {
			float2 uv_MainTex;
		};

		half4 LightingToonRamp(SurfaceOutput s, half3 lightDir, half atten) {
			half d = dot(s.Normal, lightDir) * 0.5 + 0.5;
			half3 ramp = tex2D(_Ramp, float2(d, d)).rgb;
			half4 c;
			c.rgb = s.Albedo * _LightColor0.rgb * ramp * (atten * 2);
			c.a = 0;
			return c;
		}

		void surf(Input IN, inout SurfaceOutput o) {
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb;
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
