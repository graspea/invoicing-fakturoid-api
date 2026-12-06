#!/usr/bin/env sh
# Fails unless a Graspea.Fakturoid.Client.OpenTelemetry package and the symbol package next to it are what nuget.org
# should get: the id in the given version, authors GRASPEA, the MIT license expression, README.md, the git repository url
# and commit, a LICENSE file with the original copyright notice, then GRASPEA s.r.o.'s, and the MIT permission notice,
# and no files but the library and its XML documentation for netstandard2.0 and net10.0, README.md and LICENSE.
# Lockstep: the core and the add-on always have the same version. The core package of that version must sit in the same
# folder, and every dependency group of the add-on names Graspea.Fakturoid.Client by the exact range [version], never
# "version or later".
# Dependencies: netstandard2.0 has exactly Graspea.Fakturoid.Client as [version] and
# System.Diagnostics.DiagnosticSource 9.0.x; net10.0 has exactly Graspea.Fakturoid.Client as [version].
# No Microsoft.Extensions.*, System.Net.Http or OpenTelemetry* package may appear anywhere. The DiagnosticSource version
# is checked as 9.0.*, not as one patch version, so that a weekly patch bump of the dependency does not fail a release.
# The .snupkg of the same name carries the two PDBs of the library and nothing else.
# Usage: scripts/check-nupkg-opentelemetry.sh <file.nupkg> <expected version>
set -eu
[ "$#" -eq 2 ] || { echo "usage: $0 <file.nupkg> <expected version>" >&2; exit 2; }
pkg=$1
version=$2
id=Graspea.Fakturoid.Client.OpenTelemetry
core=Graspea.Fakturoid.Client
lib=lib/netstandard2.0/$id
lib10=lib/net10.0/$id
repository=https://github.com/graspea/invoicing-fakturoid-api.git
symbols=${pkg%.nupkg}.snupkg

fail() { echo "$1: $2" >&2; exit 1; }

# The text of the only <$1> element of $nuspec; two elements give two lines and fail the comparison.
element() { printf '%s\n' "$nuspec" | sed -n "s:^ *<$1>\(.*\)</$1>\$:\1:p"; }

# check_package <file> <entry>...: the id, the version and these entries (plus the parts every package has) are there,
# and nothing else is.
check_package() {
  file=$1
  shift
  [ -f "$file" ] || fail "$file" "not found"
  nuspec=$(unzip -p "$file" "$id.nuspec" | tr -d '\r')
  [ "$(element id)" = "$id" ] || fail "$file" "the id is not $id"
  [ "$(element version)" = "$version" ] || fail "$file" "the version is not $version"
  entries=$(unzip -Z1 "$file")
  for entry in _rels/.rels '[Content_Types].xml' "$id.nuspec" "$@"; do
    printf '%s\n' "$entries" | grep -qFx "$entry" || fail "$file" "missing $entry"
    entries=$(printf '%s\n' "$entries" | grep -vFx "$entry" || true)
  done
  # What remains is the core-properties part, nuget.psmdcp (a random name with older SDKs).
  stray=$(printf '%s\n' "$entries" | grep -vEx 'package/services/metadata/core-properties/[^/]+\.psmdcp' || true)
  [ -z "$stray" ] || { echo "$file: unexpected files:" >&2; printf '%s\n' "$stray" >&2; exit 1; }
}

[ "${pkg##*/}" = "$id.$version.nupkg" ] || fail "$pkg" "the file name is not $id.$version.nupkg"

check_package "$pkg" README.md LICENSE "$lib.dll" "$lib.xml" "$lib10.dll" "$lib10.xml"
[ "$(element authors)" = GRASPEA ] || fail "$pkg" "the authors are not GRASPEA"
printf '%s\n' "$nuspec" | sed 's/^ *//' | grep -qFx '<license type="expression">MIT</license>' || fail "$pkg" "no MIT license expression"
[ "$(element readme)" = README.md ] || fail "$pkg" "the readme is not README.md"
# SourceLink: the url and the commit the package was built from. A tag or pull request build has no branch.
[ "$(printf '%s\n' "$nuspec" | grep -c '<repository ')" = 1 ] || fail "$pkg" "expected one repository element"
repo=$(printf '%s\n' "$nuspec" | grep '<repository ')
printf '%s\n' "$repo" | grep -qF ' type="git"' || fail "$pkg" "the repository type is not git"
printf '%s\n' "$repo" | grep -qF " url=\"$repository\"" || fail "$pkg" "the repository url is not $repository"
printf '%s\n' "$repo" | grep -qE ' commit="[0-9a-f]{40}"' || fail "$pkg" "no repository commit"

# One line per dependency, "<group>|<id>|<version>", sorted. The group is the target framework of the enclosing group.
dependencies=$(printf '%s\n' "$nuspec" | awk '
  /<group / { match($0, /targetFramework="[^"]*"/); group = substr($0, RSTART + 17, RLENGTH - 18) }
  /<dependency / {
    match($0, / id="[^"]*"/); dep = substr($0, RSTART + 5, RLENGTH - 6)
    match($0, / version="[^"]*"/); ver = substr($0, RSTART + 10, RLENGTH - 11)
    print group "|" dep "|" ver
  }' | LC_ALL=C sort)
groups=$(printf '%s\n' "$nuspec" | grep '<group' | sed 's/^ *//' | LC_ALL=C sort || true)
[ "$groups" = '<group targetFramework=".NETStandard2.0">
<group targetFramework="net10.0">' ] || fail "$pkg" "the dependency groups are not netstandard2.0 and net10.0: $groups"
# Nothing of OpenTelemetry, Microsoft.Extensions or System.Net.Http, in any group: the add-on speaks System.Diagnostics only.
forbidden=$(printf '%s\n' "$dependencies" | grep -E '\|(Microsoft\.Extensions\.|OpenTelemetry|System\.Net\.Http)' || true)
[ -z "$forbidden" ] || fail "$pkg" "a forbidden dependency: $forbidden"
# The core, in exactly the package's own version, in both groups. [version] is an exact range; a bare version means
# "or later", which lets NuGet restore a newer core next to this add-on.
printf '%s\n' "$dependencies" | grep -qFx ".NETStandard2.0|$core|[$version]" || fail "$pkg" "lockstep: netstandard2.0 does not depend on $core exactly [$version]: $(printf '%s\n' "$dependencies" | grep -F "|$core|" | tr '\n' ' ')"
printf '%s\n' "$dependencies" | grep -qFx "net10.0|$core|[$version]" || fail "$pkg" "lockstep: net10.0 does not depend on $core exactly [$version]: $(printf '%s\n' "$dependencies" | grep -F "|$core|" | tr '\n' ' ')"
[ "$(printf '%s\n' "$dependencies" | grep -cF "|$core|")" = 2 ] || fail "$pkg" "lockstep: expected one $core dependency per group"
# The core package of the same version is next to this one.
corepkg=$(dirname "$pkg")/$core.$version.nupkg
[ -f "$corepkg" ] || fail "$pkg" "lockstep: $corepkg not found; both packages carry the same version"
coreversion=$(unzip -p "$corepkg" "$core.nuspec" | tr -d '\r' | sed -n 's:^ *<version>\(.*\)</version>$:\1:p')
[ "$coreversion" = "$version" ] || fail "$corepkg" "lockstep: the core version is $coreversion, the add-on's is $version"
# The only other dependency: DiagnosticSource 9.0.x, on netstandard2.0 only; net10.0 has it in the shared framework.
others=$(printf '%s\n' "$dependencies" | grep -vF "|$core|" || true)
printf '%s\n' "$others" | grep -qE '^\.NETStandard2\.0\|System\.Diagnostics\.DiagnosticSource\|9\.0\.[0-9]+$' || fail "$pkg" "netstandard2.0 does not depend on System.Diagnostics.DiagnosticSource 9.0.x: $others"
[ "$(printf '%s\n' "$others" | grep -c .)" = 1 ] || fail "$pkg" "unexpected dependencies besides the core and System.Diagnostics.DiagnosticSource on netstandard2.0: $others"

# LICENSE: the whole text, word for word (line endings aside): upstream's notice, GRASPEA s.r.o.'s, the MIT text.
license=$(unzip -p "$pkg" LICENSE | tr -d '\r')
expected='The MIT License (MIT)

Copyright (c) 2013-2014 Altairis, s. r. o.
Copyright (c) 2025-2026 GRASPEA s.r.o.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.'
[ "$license" = "$expected" ] || fail "$pkg" "LICENSE is not the expected text (original notice, GRASPEA s.r.o., MIT permission notice)"
# An extensionless file packed with PackagePath \ gets the part name //LICENSE, which is not a valid OPC part name.
# A plain assignment, so that an unzip that matches nothing stops the script instead of passing an empty text.
types=$(unzip -p "$pkg" '\[Content_Types\].xml')
if printf '%s\n' "$types" | grep -q 'PartName="[^"]*//'; then
  fail "$pkg" "[Content_Types].xml has a part name with an empty segment"
fi

check_package "$symbols" "$lib.pdb" "$lib10.pdb"
printf '%s\n' "$nuspec" | grep -qF '<packageType name="SymbolsPackage" />' || fail "$symbols" "the package type is not SymbolsPackage"

echo "$pkg: $id $version, authors GRASPEA, MIT, README.md, LICENSE with both copyright notices and the MIT permission notice, repository commit, netstandard2.0 -> $core [$version] and System.Diagnostics.DiagnosticSource 9.0.x only, net10.0 -> $core [$version] only, no OpenTelemetry, Microsoft.Extensions or System.Net.Http dependency, no files but the libraries, XML documentation, README.md and LICENSE; $symbols: the two PDBs only"
