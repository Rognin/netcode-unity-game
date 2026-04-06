Shader "hda/MeltingGoldShader"
{
    Properties
    {
        _Color ("Base Color", Color) = (1,0.84,0,1)
        _SpecColor ("Specular Color", Color) = (1,0.9,0.6,1)
        _Shininess ("Shininess", Range(1,100)) = 50

        // Normal map for textured look
        _BumpMap ("Normal Map", 2D) = "bump" {}
        // How much does the normal map affect the object
        _BumpScale ("Bump Scale", Range(0,1)) = 1

        // Controls how much the object has melted
        _DissolveAmount ("Dissolve Amount", Range(0,1)) = 0
        
        // The color that gets applied to the object as it melts
        _GlowColor ("Glow Color", Color) = (1,0.9,0.6,1)
        
        // Higher -> melting is a bit slower and the glow starts later
        _MeltSlowdown ("Melt Slowdown", Range(1,3)) = 1
        
        // Adds a cool effect to the melting. To be honest, I'm not sure
        // how exactly this works, but it looks cool!
        _CoolEffectModifier ("Cool Effect Modifier", Range(0, 1)) = 0.5

        // Top and bottom y coordinates of the object in object space,
        // as well as the horizontal radius
        // (The SetShaderValues script sets these automatically)
        _MaxY ("Top Y of object", Float) = 1
        _MinY ("Bottom Y of object", Float) = 0
        _EdgeRadius ("Approximate horizontal radius of the object", Float) = 0
        
        // Variables that control the shape of the puddle that forms at the end
        _PuddleSpread ("Puddle spread/width", Range(0, 1)) = 0.5
        _TargetX ("Relative X center of the puddle", Float) = 0
        _TargetZ ("Relative Z center of the puddle", Float) = 0
        _PuddleHeight ("Puddle height", Range(0,1)) = 0.2
        // Controls the curve of the puddle top
        _PuddleFalloff ("Puddle falloff", Range(0.1,1)) = 0.5

        // Controls how much the added cool effect is applied
        _FlowAmount ("Flow Amount", Range(0,1)) = 0.05
        
        // Different seeds lead to slightly different randomized malting patterns
        _RandomSeed ("Random Seed", Float) = 10
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Transparent" }

        Pass
        {
            // This version does not have transparency, but I might add it in the future 
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"

            uniform float4 _Color;
            uniform float4 _SpecColor;
            uniform float _Shininess;
            uniform sampler2D _BumpMap;
            uniform float _BumpScale;

            uniform float _DissolveAmount;
            uniform float4 _GlowColor;
            uniform float _MeltSlowdown;
            uniform float _CoolEffectModifier;

            uniform float _MinY;
            uniform float _MaxY;
            uniform float _EdgeRadius;
            uniform float _PuddleSpread;

            uniform float _TargetX;
            uniform float _TargetZ;
            uniform float _PuddleHeight;
            uniform float _PuddleFalloff;

            uniform float _FlowAmount;

            uniform float _RandomSeed;

            struct vertexInput
            {
                float4 pos : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct vertexOutput
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldTangent : TEXCOORD2;
                float3 worldBinormal : TEXCOORD3;
                float2 uv : TEXCOORD4;
                float localMelt : TEXCOORD5;
            };

            // Pseudo-random number generator based on vertex position
            float Random(float3 pos)
            {
                return frac(sin(dot(pos.xyz, float3(12.9898,78.233,45.164))) * 43758.5453 + _RandomSeed);
            }

            vertexOutput vert(vertexInput input)
            {
                vertexOutput output;

                // World position
                float3 worldPosOrig = mul(unity_ObjectToWorld, input.pos).xyz;

                // Relative vertex height in the object from 0 to 1
                float vertexHeight = (input.pos.y - _MinY) / (_MaxY - _MinY);

                // Local melt factor per vertex with per-vertex randomness
                float localMelt = pow(saturate(_DissolveAmount - (1 - vertexHeight)), _MeltSlowdown);
                localMelt *= lerp(1,1.2, Random(worldPosOrig)); // add random variation
                output.localMelt = saturate(localMelt);

                // There should be no flowing by the end of the melting
                float flowFactor = 1 - _DissolveAmount;
                
                // Calculate an additional melting factor based on how far from the center the vertex is (horizontally)
                // This was supposed to work differently, but the way it works now looks cool so I left it as is
                float2 xz = input.pos.xz;
                float distXZ = length(xz);
                float edgeFactor = (1 + saturate(distXZ / _EdgeRadius)) * _CoolEffectModifier * flowFactor;
                
                // Additional vertex displacement combined into one
                float flowY = edgeFactor * localMelt * _FlowAmount * flowFactor;
                
                float3 displacedPos = input.pos.xyz;
                displacedPos.y = lerp(input.pos.y, _MinY, _DissolveAmount) + flowY;

                //Form puddle
                
                // Displace vertices outward on XZ
                float horizontalAmount = _PuddleSpread * _DissolveAmount;
                displacedPos.xz += input.pos.xz * horizontalAmount;

                // Displace towards puddle top
                float2 puddleTarget = float2(lerp(0, _EdgeRadius, _TargetX), lerp(0, _EdgeRadius, _TargetZ));
                float puddleHeight = _PuddleHeight * (_MaxY - _MinY);
                float2 horizontalPos = displacedPos.xz;
                float2 toTarget = puddleTarget - horizontalPos;
                float distToPuddleTarget = length(toTarget);
                float normalizedDist = saturate(distToPuddleTarget / (_EdgeRadius * (1 + _PuddleSpread)));
                float puddleHeightOffset = puddleHeight * pow(1.0 - normalizedDist, _PuddleFalloff) * _DissolveAmount;

                // Only apply puddle displacement to top half
                float puddleMask = step(0.5, vertexHeight);
                displacedPos.y += puddleHeightOffset * puddleMask;
                
                //Apply new position
                output.pos = UnityObjectToClipPos(float4(displacedPos,1));
                output.worldPos = mul(unity_ObjectToWorld, float4(displacedPos,1)).xyz;
                
                // TBN for normal mapping
                output.worldNormal = UnityObjectToWorldNormal(input.normal);
                output.worldTangent = UnityObjectToWorldDir(input.tangent.xyz);
                output.worldBinormal = cross(output.worldNormal, output.worldTangent) * input.tangent.w;

                output.uv = input.uv;
                return output;
            }

            float4 frag(vertexOutput input) : SV_Target
            {
                // Unoack normal map
                float3 tangentNormal = UnpackNormal(tex2D(_BumpMap, input.uv));
                tangentNormal = normalize(lerp(float3(0,0,1), tangentNormal, _BumpScale));

                // Transform normals to world space
                float3x3 TBN = float3x3(
                    normalize(input.worldTangent),
                    normalize(input.worldBinormal),
                    normalize(input.worldNormal)
                );
                float3 normalDirection = normalize(mul(tangentNormal, TBN));

                // Compute the glow factor based on melt progress for fragment
                float glowFactor = input.localMelt;

                // Lighting
                float3 lightDirection   = normalize(_WorldSpaceLightPos0.xyz);
                float3 viewDirection    = normalize(_WorldSpaceCameraPos - input.worldPos);
                float3 reflectDirection = reflect(-lightDirection, normalDirection);

                // Diffuse
                float NdotL      = dot(normalDirection, lightDirection);
                float NdotL_Half = saturate(NdotL * 0.5 + 0.5);
                float3 diffuse   = _Color.rgb * NdotL_Half;

                // Specular
                float spec       = pow(max(0, dot(reflectDirection, viewDirection)), _Shininess);
                float3 specular  = _SpecColor.rgb * spec;
                float3 ambient   = UNITY_LIGHTMODEL_AMBIENT.rgb * _Color.rgb;

                // Combine into final color
                float3 finalColor = diffuse + specular + ambient + glowFactor * _GlowColor.rgb;

                // No transparency in this version
                float alpha = 1.0;

                return float4(finalColor, alpha);
            }

            ENDCG
        }
    }

    FallBack "Diffuse"
}
