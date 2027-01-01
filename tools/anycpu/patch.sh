#!/bin/sh
cd "$(dirname "$0")/../.." || exit 1
docker run --rm -v "$PWD/game:/game" -v "$PWD/tools/anycpu:/tools" --entrypoint sh stardew-host \
	-c 'dotnet /tools/anycpu.dll /game $(ls -d /usr/share/dotnet/shared/Microsoft.NETCore.App/6.*)'
