using UnityEngine;

public class DynamicLightFog : MonoBehaviour
{
    //https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting-reference/lighting-window
    //https://medium.com/unity-coder-corner/illuminating-the-dark-crafting-complete-darkness-in-unity-4ebb572d753b
    [SerializeField] private Light playerLight;
    [Range(0f, 1f)] private float fogStartMultiplier = 0.3f;

    private float fogEndBuffer = 0.2f;

    private float minFogStart = 0.2f;
    private float minFogEnd = 0.8f;

    void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Color.black;
    }

    void Update()
    {
        if (playerLight == null)
        {
            return;
        }

        //https://discussions.unity.com/t/fog-and-render-settings-question/574062
        //https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/rendersettings/fogenddistance
        RenderSettings.fogStartDistance = Mathf.Max(minFogStart, playerLight.range * fogStartMultiplier);
        RenderSettings.fogEndDistance = Mathf.Max(minFogEnd, playerLight.range + fogEndBuffer);
    }
}

//Pour le shader
/* ChatGPT

 I want the same effect that the fog does in unity, except i want to be able to see lights further than the fog goes. is there any way to achieve this?


//
Yes, absolutely. And what you're describing is actually a pretty interesting lighting effect.

The problem is that Unity's built-in fog is applied to everything in the scene, regardless of whether an object has its own light source.

So, even if you have a glowing object, a torch, or another character with a light source beyond your player's fog distance, the fog will still hide it.

There are a few ways to achieve what you want.

## Option 1: Use custom shaders (my recommendation)

Instead of relying on Unity's global fog, you can create a custom fog effect that takes lighting into consideration.

The idea would be:

- Objects without lights get obscured by the fog.
- Objects illuminated by lights can remain visible beyond the fog distance.
- Your player's light still controls the visibility radius.
- Other light sources can illuminate their surroundings through the darkness.

You could achieve this with a custom shader that calculates fog opacity based on distance and light contribution.

For example, conceptually:

hlsl

```hlsl
float fogFactor = saturate(
    (distanceFromCamera - fogStart) /
    (fogEnd - fogStart)
);

float visibility = 1.0 - fogFactor;

// Increase visibility based on nearby light contribution.
visibility = max(visibility, additionalLightContribution);

finalColor = lerp(fogColor, objectColor, visibility);
```

This is simplified pseudocode, but illustrates the idea.

## Option 2: Use a darkness overlay

Another approach is to avoid Unity's built-in fog entirely.

Instead:

- Make the environment dark.
- Use lights to illuminate objects.
- Add a custom screen-space fog or darkness effect.
- Make the effect respond to other light sources.

This gives you considerably more control over what the player can see.

## Option 3: Use separate rendering layers

You could also put objects that should remain visible into a separate rendering layer.

For example:

- Default layer: affected by fog.
- IlluminatedObjects layer: rendered without fog.

This is relatively straightforward, but it has limitations: objects won't naturally become visible and invisible depending on nearby light sources unless you implement additional logic.

## What I'd recommend for your game

I'd lean towards Option 1: custom shader-based fog.

However, there's one important question that would influence how I'd implement it:

Which rendering pipeline are you using in Unity?

1. Rendering pipeline

Built-in Render Pipeline

URP URP (Universal Render Pipeline)

HDRP (High Definition Render Pipeline)

I'm not sure

2. How should other lights behave?

Objects should become visible dynamically when illuminated by another light source.

glow Only the light sources themselves should be visible through the fog.

Both the light sources and the objects illuminated by them should be visible.

 Submit

With those two details, I can help you build a solution that works with your existing `DynamicLightFog` script rather than having to completely redesign your lighting system.
//


I'm using URP and I want this behavior: glow. Please show me how to implement it in Unity.


// 
 Perfect\! Since you're using URP and only want the actual light sources to be visible through the fog (not the objects they illuminate), we can achieve this without replacing your entire fog system.

I'd recommend using a separate rendering layer and an additional URP camera.

The result will look something like this:

- Your existing fog continues hiding the environment.
- Torches, glowing crystals, lamps, etc. remain visible beyond the fog.
- Objects illuminated by those lights remain hidden.
- The light sources are still properly occluded by walls and other geometry.

We'll use URP camera stacking to accomplish this. An Overlay Camera can render additional objects over the Base Camera's image while retaining its depth buffer, allowing normal depth testing.

Unity Editor

+1

## 1. Create a new rendering layer

In Unity:

1. Open Edit → Project Settings → Tags and Layers.
2. Create a new layer called `FogVisible`.
3. Assign this layer to the GameObjects representing your light sources.

For example:

Example: How to create a custom rendering effect using the Render Objects Renderer Feature | Universal RP | 16.0.6

Assign the FogVisible layer

Low Poly Cave Environment

Objects you want visible

Important: Only assign the layer to the visible mesh of the light source. Don't assign it to the entire surrounding environment.

## 2. Create a second camera

We'll use this camera exclusively for objects on the `FogVisible` layer.

1. Select your Main Camera.
2. Create a new Camera as a child of it.
3. Name it `FogVisibleCamera`.
4. Set its Transform position and rotation to `(0, 0, 0)` relative to the Main Camera.

Configure its Camera component:

URPで複数のカメラを重ねて表示する方法【Unity】 - (:3\[kanのメモ帳\]

[kan-kikuchi.hatenablog.com](<https://kan-kikuchi.hatenablog.com/entry/URP_Camera_Overlay?utm_source=chatgpt.com>)

| Setting | Value |
| --- | --- |
| Render Type | Overlay |
| Clear Depth | Disabled |
| Culling Mask | FogVisible |
| Projection | Match Main Camera |

Now select your Main Camera.

Under its Camera component, find Stack and add `FogVisibleCamera`.

Also:

- Remove `FogVisible` from the Main Camera's Culling Mask.
- Keep all your normal environment layers enabled.

This means your main camera renders the environment, while the second camera renders only the special objects.

## 3. Create a material that ignores fog

This is the important part\!

Simply using an Unlit material isn't necessarily enough. We want a shader that explicitly doesn't apply Unity's fog calculations.

Create a new shader:

`Assets → Create → Shader → Unlit Shader`

Name it `UnfoggedEmission`.

Replace its contents with:

hlsl

```hlsl

Shader "Custom/URP/UnfoggedEmission"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _EmissionColor ("Emission Color", Color) = (2,1,0.5,1)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "UnfoggedEmission"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _EmissionColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;

                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return _BaseColor + _EmissionColor;
            }

            ENDHLSL
        }
    }
}
```

This shader:

- Doesn't calculate fog.
- Doesn't calculate lighting.
- Outputs the object's base color plus emission.
- Still respects depth testing, so walls can hide the light source.

The important detail is that we haven't included URP's fog shader variants or fog blending.

## 4. Create your material

1. Right-click in your Project window.
2. Select Create → Material.
3. Name it `MAT_UnfoggedEmission`.
4. Change its Shader to `Custom → URP → UnfoggedEmission`.
5. Assign it to your torch, crystal, lamp, or other light-source mesh.

You can adjust the Base Color and Emission Color in the Inspector.

For example:

Magic Cristal Mega Pack

[gameassetdeals.com](<https://www.gameassetdeals.com/asset/281049/magic-cristal-mega-pack?utm_source=chatgpt.com>)

## 5. Add Bloom (optional, but recommended)

If you want the objects to actually glow rather than simply remain visible:

1. Enable HDR on your Main Camera.
2. Create a Global Volume.
3. Add a Bloom override.
4. Enable Bloom.
5. Adjust the Intensity and Threshold.

Use an emission color with values above 1 to get a stronger HDR glow.

Hunter's Moon Is a Folk Horror Adventure Based on England's Real Life Witch Hunts | Push Square

[pushsquare.com](<https://www.pushsquare.com/news/2026/09/hunters-moon-is-a-folk-horror-adventure-based-on-englands-real-life-witch-hunts?utm_source=chatgpt.com>)

Bloom is a post-processing effect, so make sure it is applied to the final camera output in your camera stack.

## 6. Test the result

Your rendering setup should now look like this:

Main Camera

Base

Renders the environment with your existing dynamic fog.

FogVisibleCamera

Overlay

Renders only FogVisible objects with the fog-free shader.

DynamicLightFog

Unchanged

Continues controlling fog distance using the player's light range.

One important detail: the actual `Light` component doesn't render a visible object by itself. You need a mesh representing the light source, such as a torch flame, light bulb, or glowing crystal.

Also, keep `Clear Depth` disabled on the Overlay Camera. This preserves depth testing against the environment, so opaque walls can still hide your glowing objects.

Unity Editor

+1

## A small recommendation

I'd start with just one glowing object to test this system before applying it to all your lights.

If it works, you should get exactly the effect you're after:

- Visible A glowing crystal beyond the fog.
- Visible A torch flame beyond the fog.
- Hidden The environment around those objects.
- Hidden Other objects illuminated by those lights.

One limitation: This approach makes the light-source meshes visible through fog, but doesn't make their light illuminate otherwise fog-hidden objects. That's intentional based on what you described.

For reference, Unity's documentation on [URP camera stacking](<https://docs.unity.com/en-us/engine/6000.0/manual/cameras/urp/advanced?utm_source=chatgpt.com>) explains the rendering behavior we're using here.

Happy lighting\! 😄


//
Shader "Custom/URP/UnfoggedGlow"
{
    Properties
    {
        _GlowColor ("Glow Color", Color) = (1, 0.5, 0.1, 1)
        _GlowIntensity ("Glow Intensity", Range(0, 10)) = 3
        _GlowPower ("Glow Falloff", Range(0.5, 8)) = 2
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Pass
        {
            Name "UnfoggedGlow"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One
            ZWrite Off
            ZTest LEqual
            Cull Back

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _GlowColor;
                float _GlowIntensity;
                float _GlowPower;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);

                output.positionHCS = TransformWorldToHClip(positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewDirWS = GetWorldSpaceViewDir(positionWS);

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.normalWS);
                float3 viewDir = normalize(input.viewDirWS);

                float fresnel = 1.0 - saturate(dot(normal, viewDir));
                fresnel = pow(fresnel, _GlowPower);

                float alpha = fresnel;

                half3 color = _GlowColor.rgb * _GlowIntensity;

                return half4(color, alpha);
            }

            ENDHLSL
        }
    }
}

or make it only glow in the center of the sphere? if its possible?
and also, is it possible to make the sphere invisible (but not the light) once the object is in the viewing distance (not in the fog)?
//

Yes to both\! And actually, I think what you're describing will look much better for your lighting system.

We can make two changes:

1. Make the glow strongest in the center of the sphere instead of around its edges.
2. Make the sphere disappear when the player gets close enough, while keeping the actual Unity Light completely unaffected.

Let's tackle both.

## 1. Change the glow to originate from the center

Your current shader uses a Fresnel effect:

hlsl

```hlsl
float fresnel = 1.0 - saturate(dot(normal, viewDir));
```

This makes the edges glow more strongly than the center.

We can replace that with a radial falloff based on the sphere's UV coordinates.

Here's the updated shader:

hlsl

```hlsl


Shader "Custom/URP/UnfoggedGlow"
{
    Properties
    {
        _GlowColor ("Glow Color", Color) = (1, 0.5, 0.1, 1)
        _GlowIntensity ("Glow Intensity", Range(0, 10)) = 3
        _GlowPower ("Glow Falloff", Range(0.5, 8)) = 2
        _GlowCenter ("Glow Center", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Pass
        {
            Name "UnfoggedGlow"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One
            ZWrite Off
            ZTest LEqual
            Cull Back

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _GlowColor;
                float _GlowIntensity;
                float _GlowPower;
                float4 _GlowCenter;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;

                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.positionHCS =
                    TransformWorldToHClip(output.positionWS);

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float distanceFromLight =
                    distance(input.positionWS, _GlowCenter.xyz);

                float radius = 0.5;

                float glow = saturate(
                    1.0 - distanceFromLight / radius
                );

                glow = pow(glow, _GlowPower);

                half3 color = _GlowColor.rgb * _GlowIntensity;

                return half4(color, glow);
            }

            ENDHLSL
        }
    }
}

```

One caveat: This shader uses UV coordinates, so the glow is centered on the sphere's UV map, not necessarily the camera-facing center. Depending on the sphere's UV layout, you may see seams or unevenness.

For a proper circular glow, I'd eventually use a billboard shader instead. But this is a useful first experiment.

## 2. Make the sphere disappear when the player gets close

This is much easier\!

We can use a small script that controls the sphere's Mesh Renderer based on the distance between the player and the light source.

Importantly, it won't disable the actual Light component.

Create a script called `LightVisualDistance.cs`:

csharp

```csharp


using UnityEngine;

public class LightVisualDistance : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private MeshRenderer visualRenderer;
    [SerializeField] private Light sourceLight;

    [SerializeField] private float disappearDistance = 8f;

    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (player == null || visualRenderer == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        visualRenderer.enabled = distance > disappearDistance;

        if (sourceLight != null)
        {
            visualRenderer.GetPropertyBlock(propertyBlock);

            propertyBlock.SetVector(
                "_GlowCenter",
                sourceLight.transform.position
            );

            visualRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}

```

### Configure it in Unity

On your `LightVisual` GameObject:

1. Add the `LightVisualDistance` component.
2. Drag your player Transform into `Player`.
3. Drag the sphere's Mesh Renderer into `Visual Renderer`.
4. Set `Disappear Distance` to something like `8`.

The result:

Player far away

Glow visible

Rise of Merlin Slot Review

[casino.team](<https://casino.team/en/slot/rise-of-merlin-slot/?utm_source=chatgpt.com>)

The sphere's glow is rendered beyond the player's fog distance.

Player nearby

Glow hidden

Turning Darkness into Dread in D&D | DM Tips – My Cat Portal Studio

[mycatportal.com](<https://mycatportal.com/blogs/the-portal-log/turning-darkness-into-dread-in-dnd?utm_source=chatgpt.com>)

The visual disappears, but the actual Unity Light continues working.

## 3. An important improvement for your fog system

There's one thing I'd suggest considering.

Currently, you have two separate distances:

- `DynamicLightFog` controls the player's fog visibility.
- `LightVisualDistance` controls when the glowing sphere disappears.

You might eventually want to synchronize these distances so that the sphere disappears precisely when the player can see the actual light source normally.

For example, you could use the player's light range as the disappearance distance rather than manually entering `8`.

That way, changing the player's light range automatically updates both systems.

My recommendation: Get the center glow and distance-based visibility working independently first. Then we can connect them to your existing `DynamicLightFog` script so everything is controlled by one system.
*/