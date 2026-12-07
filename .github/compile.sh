#!/bin/bash
# Compila scripts de Unity con el compilador y las DLL de UnityEngine que trae el editor de la imagen unityci/editor,
# sin abrir Unity, así que no hace falta licencia. UnityEngine.UI es un paquete con código fuente: la primera vez se
# compila a /tmp/UnityEngine.UI.dll.
# Uso: compile.sh <salida.dll|salida.exe> <archivo.cs, carpeta o -r:referencia.dll>...
set -euo pipefail
data=${UNITY_DATA:-/opt/unity/Editor/Data}
out=$1
shift

if [ -x "$data/NetCoreRuntime/dotnet" ] && [ -f "$data/DotNetSdkRoslyn/csc.dll" ]; then
    csc=("$data/NetCoreRuntime/dotnet" exec "$data/DotNetSdkRoslyn/csc.dll")
else
    csc=("$data/MonoBleedingEdge/bin/mono" "$(find "$data" -name csc.exe | head -1)")
fi
api=$(dirname "$(find "$data/MonoBleedingEdge/lib/mono" -path '*/4.7.1-api/mscorlib.dll' | head -1)")

refs=(-r:"$api/mscorlib.dll" -r:"$api/System.dll" -r:"$api/System.Core.dll" -r:"$api/System.Data.dll"
      -r:"$api/Facades/netstandard.dll")
for dll in "$data"/Managed/UnityEngine/*.dll; do
    refs+=(-r:"$dll")
done
# Los símbolos que Unity define al compilar el paquete con los módulos que usa el proyecto
defines="UNITY_2019_1_OR_NEWER;UNITY_2020_1_OR_NEWER;UNITY_2021_1_OR_NEWER;UNITY_2021_3_OR_NEWER"
defines+=";PACKAGE_PHYSICS;PACKAGE_PHYSICS2D;PACKAGE_ANIMATION;PACKAGE_TILEMAP"

ui=/tmp/UnityEngine.UI.dll
if [ ! -f "$ui" ]; then
    ugui=$(find "$data/Resources/PackageManager/BuiltInPackages" -maxdepth 1 -name 'com.unity.ugui*' | head -1)
    ui_sources=()
    while IFS= read -r f; do ui_sources+=("$f"); done < <(find "$ugui/Runtime" -name '*.cs' | sort)
    echo "UnityEngine.UI: ${#ui_sources[@]} archivos de $ugui"
    "${csc[@]}" -nologo -nostdlib -noconfig -nowarn:0618,0649 -define:"$defines" -target:library -out:"$ui" \
        "${refs[@]}" "${ui_sources[@]}"
fi
refs+=(-r:"$ui")

sources=()
for arg in "$@"; do
    if [[ $arg == -r:* ]]; then
        refs+=("$arg")
    elif [ -d "$arg" ]; then
        while IFS= read -r f; do sources+=("$f"); done < <(find "$arg" -name '*.cs' | sort)
    else
        sources+=("$arg")
    fi
done
target=library
if [[ $out == *.exe ]]; then
    target=exe
fi

echo "${#sources[@]} archivos, compilador: ${csc[*]}"
"${csc[@]}" -nologo -nostdlib -noconfig -target:$target -out:"$out" "${refs[@]}" "${sources[@]}"
