#!/bin/sh
# Oyunun kural kodunu Unity olmadan derler ve sınar. .NET 10 SDK gerekir (apt-get install dotnet-sdk-10.0).
cd "$(dirname "$0")/kural" || exit 1
dotnet run -c Release || exit 1
[ "$1" = "bot" ] && dotnet run -c Release -- 3
exit 0
