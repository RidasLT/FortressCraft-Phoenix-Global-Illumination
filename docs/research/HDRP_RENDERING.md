# Stage 0.6-T0-B · Offline READY · STOP before install · 2026-12-22

Marker contract 0.6.0-t0b:
- Procedural SV_VertexID clip-space geometry: 12 vertices, 4 non-overlapping triangles, 192 px cyan with a 64 px magenta indicator.
- Blend Off, ColorMask RGB, ZTest Always, ZWrite Off, Cull Off.
- Explicit slice 0 with Load/Store, full viewport, restored afterwards. BeforePostProcess.
- Flip hypothesis `graphicsUVStartsAtTop ? -1 : +1`, so the expected magenta corner is screen top-right. Unverified.
- The world fade itself is an AfterPostProcess custom post process.

[T0-B report](../research/CLAUDE_T0B_RENDERING_READINESS.md) · [Evidence](../evidence/stage-0.6-t0b/README.md)

# 0.5.4 live · PARTIAL PASS · STOP

[Live evidence](../evidence/stage-0.5.4/live-20261222/README.md) supersedes offline readiness below. GI05-Test only, 9,094 accepted, two state-only ExpectedExit, zero duplicates or unexpected callbacks. Array slice 0 and shader guards passed. Recorded 160 draws from accepted 121 over 2.494046 s, zero on re-entry. Owner saw no marker. Visible output NO-GO, cause unresolved. Package retired. Qwen should distinguish CPU recording from visible pixels. A future separately authorized offline review could trace triangle projection, shader state, slice binding and subsequent color writes. No repeat trial, GI work or deployment authorized.

# Stage 0.5.4 · Offline READY · STOP

Direct drawing requires the measured one-slice RGBA16F array and 1:1 current pixel mapping. Explicit slice 0, Load/Store and bounded viewport, no scene input. Runtime shader resolution, viewport orientation and pixels remain unverified.

[Method D and Qwen handoff](../STAGE_0_5_4_DIRECT_MARKER.md) · [One-process verification plan](../STAGE_0_5_4_TEST_PLAN.md)

## Earlier evidence

# Stage 0.5.3 · Live diagnostics PASS · isolation PARTIAL · STOP · 2026-12-22

GI05-Test BeforePostProcess at accepted 121, frame 9682. Color RTHandle backed by 3840×2160 Tex2DArray R16G16B16A16_SFloat, depth 1, samples 1, hardware dynamic resolution enabled, XY scale 1 and copy bits 31. Only tex2D failed in all ten samples.

[Measurements, scope exception and Qwen method decision](../evidence/stage-0.5.3/live-20261222/README.md) · [Predicate results](../evidence/stage-0.5.3/live-20261222/predicates.csv)

## Historical record

# Stage 0.5.3 · Offline READY · STOP

Verified installed CopyTexture, CustomPassUtils.Copy, Blitter, CoreUtils draw and RTHandles APIs. Copy rejects MSAA in the utility path. BeforePostProcess is outside the installed custom-pass helper resolve gate. Treat backing and viewport as distinct. No new live rendering evidence.

[Diagnostic and method comparison](../STAGE_0_5_3_BUFFER_DIAGNOSTICS.md) · [Live plan](../STAGE_0_5_3_TEST_PLAN.md)

## Earlier evidence

# Stage 0.5.2 · Live PARTIAL · Visible NO-GO · STOP · 2026-12-22

A present color RTHandle does not establish compatible backing storage. Accepted 121 on frame 3330 failed before GetTemporaryRT. No RenderGraph copy path or output verified. Preserve strict checks.

[Live evidence and fault sequence](../evidence/stage-0.5.2/live-20261222/README.md)

## Historical record before verification

# Stage 0.5.2 · Offline READY · STOP

BeforePostProcess uses borrowed graph color. Same-format temporary cyan tile, copy only on the validated camera, immediate release command. Log counts cannot prove GPU submission, appearance or duration.

[Technical handoff](../STAGE_0_5_2_VISIBLE_PROBE.md) · [Live plan](../STAGE_0_5_2_TEST_PLAN.md)

## Earlier evidence

# Rendering evidence and gates

**OBSERVED** · K/validation.md records D3D12 and Phoenix HDRP Asset in one Windows session. **STATIC** · Stage 0 §2 lists HighDefinition.Runtime and Core.Runtime. **COMMUNITY** · K/validation.md also describes Vulkan on Windows. Neither a bundled D3D12Core.dll nor a GPU model identifies the active device in every session.

## Evidence required before choosing a route · PLAN

| Question | Minimum useful evidence |
|---|---|
| Which pipeline renders gameplay? | Record Unity version, SystemInfo.graphicsDeviceType, device, current pipeline asset type/name, quality level and [camera transitions](UNITY_LIFECYCLE.md). Correlate callbacks with the actual view. |
| Can built-in GI run? | Inspect exact HDRP asset support, effective camera frame settings, active Volume stack and overrides, quality and ray tracing support. Evaluate SSGI and RTGI separately. Require controlled off/on output and GPU timing before declaring either effective. |
| Can a custom pass execute? | Inspect shipped CustomPass and CustomPassVolume signatures, injection points, camera masks, frame settings, buffer access and RenderGraph constraints. Later prove one isolated callback on the intended camera, then a reversible visible marker and clean removal. A marker proves only that path. |
| Can compute write a usable volume? | Query supportsComputeShaders, supports3DTextures, dimension limits and per-format sampling, rendering and load/store support for actual GraphicsFormat mappings of RInt and ARGBHalf. Separately prove 3D random-write creation, kernel availability, dispatch and expected readback on a tiny owned target. |

Do not infer HDRP behavior from OnRenderImage, OnPreRender, RenderWithShader or a legacy Blit. Verify depth, normals, color availability, scale, exposure and read/write hazards at the chosen point. Phoenix sun, emissive properties, geometry access, stripped variants and temporal stability remain open. Avoid shared material edits.

## AssetBundles · PLAN

**COMMUNITY** · K/validation.md reports AssetBundle.LoadFromFile for a model and a separate Editor builder with explicit graphics APIs. Quest Assistant has no equivalent shader test.

For a later authorized experiment use a disposable matching Unity 6000.2.7f2 Windows project, compatible HDRP package and active HDRP asset. Record target, graphics API list including the tested backend, variant retention, kernel names, dependencies and bundle hash. Restore builder settings. Use original licensed test content only.

Resolve the actual installed content root separately for local and subscribed layouts. Check missing file, load failure, asset names/types, dependencies, shader.isSupported, required passes, keywords, bindings and compute kernels independently. A loaded bundle can still render pink or omit a kernel. Compare a known simple control against each new asset. Keep an ownership ledger for loaded assets and instances. Release consumers before unloading owned contents and avoid invalidating shared references. No Editor, bundle, shader, dispatch, pass, performance or GI test occurred in Stage 0.2.

**LIVE 0.4** · First menu Phoenix HDRP Asset changed to Phoenix HDRP Asset GPU Resident Drawer during gameplay and remained on return. Re-read at bind. Five Workshop mods confound attribution. Custom Pass support true, SSGI and ray tracing false on gameplay asset. R32_SInt sampling false despite load/store support. Route C selected conditionally. See [format limits and installed RenderGraph path](../STAGE_0_5_CUSTOM_PASS.md).

**LIVE 0.5** · [Silent Execute verified](../STAGE_0_5_CUSTOM_PASS.md) on three player camera bindings. One unclassified rejected callback per binding. Visible blocked. Color, depth and normal handle presence alone establishes no pixel access.





