#!/usr/bin/env bash
set -euo pipefail
# One-time cleanup authorized for MatchMatch only. Run after the replacement release.
[[ "$GITHUB_REPOSITORY" == "ARMoir/MatchMatch" ]]
url="https://github.com/$GITHUB_REPOSITORY.git"
gh auth setup-git
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
git clone --mirror "$url" "$work/repo.git"
cd "$work/repo.git"
git for-each-ref --format='%(objectname) %(refname)' refs/heads refs/tags > "$work/refs"
test "$(git rev-parse refs/heads/master)" = "$GITHUB_SHA"
# Refuse to touch unexpected branches or manual release tags.
while read -r old ref; do
  case "$ref" in
    refs/heads/master|refs/heads/archive/pre-ai|refs/tags/matchmatch-build-*) ;;
    *) echo "Unexpected ref $ref; aborting before push"; exit 1 ;;
  esac
done < "$work/refs"
git show-ref --verify refs/heads/archive/pre-ai
printf '%s\n' f0f47bb05cdddb765df0f04fa907674e0cdb2f50 57d86a62bbc96352c570c8e8769b50e557d17263 > "$work/legacy-blobs"
pattern='(?i)(^|/)(seguisym\.ttf|opensansemoji\.ttf|[^/]+\.apk)$'
git filter-repo --force --path-regex "$pattern" --invert-paths --strip-blobs-with-ids "$work/legacy-blobs"
git rev-list --objects --branches --tags > "$work/reachable"
if grep -Ei '(^|/| )(seguisym\.ttf|opensansemoji\.ttf|[^/ ]+\.apk)$' "$work/reachable" || grep -Ff "$work/legacy-blobs" "$work/reachable"; then
  echo "Legacy assets still reachable; aborting"; exit 1
fi
# Verify all refs exist, have the intended files, and haven't changed upstream.
git cat-file -e refs/heads/master:MatchMatch/Assets/NotoSansSymbols2-Regular.ttf
git cat-file -e refs/heads/master:MatchMatch/Assets/NotoEmoji.ttf
git cat-file -e refs/heads/archive/pre-ai:MatchMatch/MainActivity.cs
leases=()
updates=()
while read -r old ref; do
  git show-ref --verify "$ref"
  leases+=("--force-with-lease=$ref:$old")
  updates+=("$ref:$ref")
done < "$work/refs"
git push --atomic "${leases[@]}" "$url" "${updates[@]}"
# Check remote branches and tags after the atomic push.
git ls-remote --refs "$url" refs/heads/master refs/heads/archive/pre-ai 'refs/tags/matchmatch-build-*' > "$work/remote"
while read -r new ref; do
  test "$(git rev-parse "$ref")" = "$new"
done < "$work/remote"
echo "Targeted history rewrite pushed. Unreachable objects, hidden PR refs and caches are not guaranteed purged."
