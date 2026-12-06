#!/usr/bin/env sh
# Fails unless a Graspea.Fakturoid.Client package and the symbol package next to it are what nuget.org should get: the
# id Graspea.Fakturoid.Client in the given version, authors GRASPEA, the MIT license expression, README.md,
# the git repository url and commit, two dependency groups, net10.0 with no dependency and netstandard2.0 with
# System.Text.Json as its only dependency, a LICENSE file with the original copyright notice, then GRASPEA s.r.o.'s, and
# the MIT permission notice (MIT asks for both in all copies), and no files but the library and its XML documentation
# for netstandard2.0 and net10.0, README.md and LICENSE (the demo app, the purge tool and the checks are never packed).
# The .snupkg of the same name carries the two PDBs of the library and nothing else.
# Usage: scripts/check-nupkg.sh <file.nupkg> <expected version>
set -eu
[ "$#" -eq 2 ] || { echo "usage: $0 <file.nupkg> <expected version>" >&2; exit 2; }
pkg=$1
version=$2
id=Graspea.Fakturoid.Client
lib=lib/netstandard2.0/Altairis.Fakturoid.Client
lib10=lib/net10.0/Altairis.Fakturoid.Client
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
groups=$(printf '%s\n' "$nuspec" | grep '<group' | sed 's/^ *//' | LC_ALL=C sort || true)
[ "$groups" = '<group targetFramework=".NETStandard2.0">
<group targetFramework="net10.0" />' ] || fail "$pkg" "the dependency groups are not netstandard2.0 and an empty net10.0: $groups"
# The analyzer the build uses (Microsoft.CodeAnalysis.BannedApiAnalyzers) is private: leaked, it would show up here as a
# second dependency, or as files under analyzers/ (the file check above).
dependencies=$(printf '%s\n' "$nuspec" | sed -n 's/^ *<dependency id="\([^"]*\)".*/\1/p')
[ "$dependencies" = System.Text.Json ] || fail "$pkg" "the dependencies are not System.Text.Json alone: $dependencies"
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

echo "$pkg: $id $version, authors GRASPEA, MIT, README.md, LICENSE with both copyright notices and the MIT permission notice, repository commit, netstandard2.0 -> System.Text.Json only, net10.0 -> nothing, no files but the libraries, XML documentation, README.md and LICENSE; $symbols: the two PDBs only"
