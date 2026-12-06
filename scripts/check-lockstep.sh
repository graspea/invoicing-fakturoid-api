#!/usr/bin/env sh
# Fails unless the core package and the add-on package in the given folder both have exactly the expected version.
# The two packages are released together and always carry the same version; the add-on's dependency on the core is
# checked by check-nupkg-opentelemetry.sh.
# Usage: scripts/check-lockstep.sh <folder with the .nupkg files> <expected version>
set -eu
[ "$#" -eq 2 ] || { echo "usage: $0 <folder> <expected version>" >&2; exit 2; }
folder=$1
expected=$2

for id in Graspea.Fakturoid.Client Graspea.Fakturoid.Client.OpenTelemetry; do
  file=$folder/$id.$expected.nupkg
  [ -f "$file" ] || { echo "lockstep: $file not found; both packages must have version $expected" >&2; exit 1; }
  version=$(unzip -p "$file" "$id.nuspec" | tr -d '\r' | sed -n 's:^ *<version>\(.*\)</version>$:\1:p')
  [ "$version" = "$expected" ] || { echo "lockstep: $id has version $version, expected $expected" >&2; exit 1; }
done
echo "lockstep: Graspea.Fakturoid.Client and Graspea.Fakturoid.Client.OpenTelemetry both have version $expected"
