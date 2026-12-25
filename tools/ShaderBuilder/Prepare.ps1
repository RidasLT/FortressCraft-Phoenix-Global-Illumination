# Assembles the Unity 6000.2.7f2 project that builds the GI shader bundle, in build/ShaderBuilder. It does not start Unity.
# Only needed when a file in src/shaders/PhoenixUltraGI changes. Starting Unity needs the owner's authorization.
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/../..").Path; $p="$root\build\ShaderBuilder"
if(Test-Path $p){throw "$p exists"}
New-Item -ItemType Directory $p,"$p/Assets" | Out-Null
Copy-Item -Recurse "$PSScriptRoot/Packages","$PSScriptRoot/ProjectSettings" $p
Copy-Item -Recurse "$PSScriptRoot/Assets/*" "$p/Assets"
Copy-Item -Recurse "$root/src/shaders/PhoenixUltraGI","$root/src/shaders/PhoenixUltraGI.meta" "$p/Assets"
@"
Prepared $p
Build (needs the owner's authorization):
  Unity.exe -batchmode -force-d3d11 -projectPath "$p" -logFile <log> -executeMethod InferSSD.PhoenixUltraGI.Shaders.Editor.PhoenixBundleBuilder.BuildFromCommandLine -phxRequireDeterminism
Result: $p/Build/StandaloneWindows64/out. Check that the log has no 'Shader error in', then copy the bundle and
phoenix-build-manifest.json to src/shaders/prebuilt and set the new SHA-256 in src/gi/Gi.cs.
"@
