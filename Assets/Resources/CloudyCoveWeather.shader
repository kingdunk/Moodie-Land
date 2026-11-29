Shader "MoodieLand/Cloudy Cove Weather"
{
    Properties
    {
        [PerRendererData] _MainTex ("Watercolor background", 2D) = "white" {}
        _SpriteBounds ("Sprite UV bounds", Vector) = (0, 0, 1, 1)
        _StormAmount ("Cloud cover", Range(0, 1)) = 0
        _RainAmount ("Rain", Range(0, 1)) = 0
        _StormAge ("Weather time", Float) = 0
        _Clearing ("Clearing sky", Float) = 0
        _DistantGlow ("Distant cloud glow", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Vertex
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _SpriteBounds;
            float _StormAmount, _RainAmount, _StormAge, _Clearing, _DistantGlow;

            Varyings vert(Vertex input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.position);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float PaperNoise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1, 0)), f.x),
                            lerp(Hash(cell + float2(0, 1)), Hash(cell + float2(1, 1)), f.x), f.y);
            }

            float Ripples(float2 uv)
            {
                float2 grid = uv * float2(14.0, 14.0);
                float2 cell = floor(grid);
                float seed = Hash(cell);
                float phase = frac(_StormAge * (0.48 + seed * 0.12) + seed);
                float2 offset = (frac(grid) - float2(0.34 + 0.30 * seed, 0.5)) * float2(1.0, 2.8);
                float ring = 1.0 - smoothstep(0.006, 0.023, abs(length(offset) - phase * 0.28));
                return ring * smoothstep(0.03, 0.16, phase) * (1.0 - phase) * step(0.50, seed);
            }

            float RainStreaks(float2 uv)
            {
                float2 grid = float2(uv.x + uv.y * 0.16, uv.y + _StormAge * 0.58) * float2(94.0, 13.0);
                float seed = Hash(floor(grid));
                float2 drop = frac(grid);
                float width = 1.0 - smoothstep(0.011, 0.077, abs(drop.x - (0.18 + 0.64 * seed)));
                float lengthMask = smoothstep(0.10, 0.19, drop.y) * (1.0 - smoothstep(0.21, 0.37, drop.y));
                return width * lengthMask * step(0.74, seed);
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                fixed4 original = tex2D(_MainTex, input.uv) * input.color;
                float2 uv = (input.uv - _SpriteBounds.xy) / (_SpriteBounds.zw - _SpriteBounds.xy);
                float edge = abs(uv.x - 0.5) * 2.0;
                float shore = 0.193 + 0.085 * edge * edge;
                float water = smoothstep(shore + 0.015, shore + 0.055, uv.y)
                    * (1.0 - smoothstep(0.578, 0.636, uv.y));
                float sky = smoothstep(0.672 + edge * 0.109, 0.74 + edge * 0.12, uv.y);
                float corners = smoothstep(0.71, 1.0, edge) * smoothstep(0.77, 0.93, uv.y);

                float wind = _StormAge * 0.006 + _Clearing * (1.0 - _StormAmount) * 0.28;
                float2 cloudUV = float2(uv.x - wind, uv.y);
                float banks = PaperNoise(cloudUV * float2(6.0, 8.0)) * 0.63
                    + PaperNoise(cloudUV * float2(13.0, 17.0) + 9.1) * 0.27
                    + PaperNoise(cloudUV * 37.0 + 2.8) * 0.10;
                float startEdge = 1.0 - smoothstep(_StormAmount * 1.45 - 0.32, _StormAmount * 1.45, uv.x);
                float clearEdge = smoothstep((1.0 - _StormAmount) * 1.15 - 0.24,
                    (1.0 - _StormAmount) * 1.15, uv.x);
                float cloudCover = sky * (1.0 - corners * 0.94) * lerp(startEdge, clearEdge, _Clearing);
                cloudCover *= smoothstep(0.08, 0.60, banks + 0.26);

                float3 cloud = lerp(float3(0.33, 0.39, 0.51), float3(0.62, 0.62, 0.73),
                    smoothstep(0.22, 0.76, banks));
                float3 rainLight = float3(0.80, 0.86, 0.94);
                #ifndef UNITY_COLORSPACE_GAMMA
                cloud = GammaToLinearSpace(cloud);
                rainLight = GammaToLinearSpace(rainLight);
                #endif

                float3 shaded = original.rgb * lerp(float3(0.80, 0.87, 0.93),
                    float3(0.62, 0.72, 0.85), water);
                shaded = lerp(shaded, cloud, cloudCover * 0.89);
                float horizonGlow = exp(-abs(uv.y - 0.80) * 18.0) * (1.0 - corners);
                shaded = lerp(shaded, rainLight, _DistantGlow * horizonGlow * sky * 0.13);
                float lakeEdges = max(smoothstep(0.21, 0.69, edge), smoothstep(0.46, 0.60, uv.y));
                float rain = Ripples(uv) * water * lakeEdges * 0.35
                    + RainStreaks(uv) * smoothstep(0.18, 0.38, uv.y) * 0.16;
                float3 color = lerp(original.rgb, shaded, _StormAmount);
                return fixed4(lerp(color, rainLight, rain * _RainAmount), original.a);
            }
            ENDCG
        }
    }
}
