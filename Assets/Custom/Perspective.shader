Shader "Custom/Perspective"
{
    Properties
    {
        // 1. 正常可见时的材质设置
        _MainTex ("Base Texture", 2D) = "white" {}
        _NormalColor ("Normal Tint", Color) = (1, 1, 1, 1) 

        // 2. 新增：透视（被遮挡）时的颜色设置
        // 建议在这里设置一个带透明度（Alpha）的颜色
        _XRayColor ("XRay Color (Opacity)", Color) = (0, 1, 0, 0.5) 
    }
    
    SubShader
    {
        // 设置渲染队列，确保透视效果能正确渲染在不透明物体之前
        Tags { "RenderType"="Opaque" "Queue"="Geometry+1" }
        LOD 100

        // =============================================
        // Pass 1: X-Ray 效果（仅在被遮挡时渲染）
        // =============================================
        Pass
        {
            // 【核心指令1】：关闭深度写入。这个通道只负责画透视颜色，不影响深度排序。
            ZWrite Off 
            // 【核心指令2】：仅在深度【大于】当前像素深度（即被遮挡）时渲染。
            ZTest Greater 
            // 【核心指令3】：开启混合模式。实现半透明透视效果。
            Blend SrcAlpha OneMinusSrcAlpha 

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
            };

            fixed4 _XRayColor; // 引用透视颜色属性

            v2f vert (appdata v)
            {
                v2f o;
                // 转换顶点到裁剪空间
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 关键点：被遮挡时只返回我们设置的透视颜色
                return _XRayColor;
            }
            ENDCG
        }

        // =============================================
        // Pass 2: 正常渲染（仅在可见时渲染）
        // =============================================
        Pass
        {
            // 【核心指令1】：开启深度写入。正常可见时需要写入深度。
            ZWrite On 
            // 【核心指令2】：使用默认深度测试（小于等于时通过）。正常可见时渲染。
            ZTest LEqual 
            // 【核心指令3】：关闭混合（或根据贴图调整，这里为了简单演示设为不透明）
            Blend Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _NormalColor; // 引用正常贴图颜色

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 采样贴图颜色并乘上正常 Tint 颜色
                fixed4 col = tex2D(_MainTex, i.uv) * _NormalColor;
                return col;
            }
            ENDCG
        }
    }
    // 降级：如果旧硬件不支持，则使用默认的 Diffuse，避免出错
    FallBack "Diffuse"
}
