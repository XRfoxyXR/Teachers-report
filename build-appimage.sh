#!/usr/bin/env bash
# Запуск из корня Teachers-report после dotnet publish для linux-x64.
set -euo pipefail
export LC_ALL=C.UTF-8
fail() { printf 'Ошибка: %s\n' "$*" >&2; exit 1; }
[[ $(uname -m) == x86_64 ]] || fail "Нужна система Linux x86_64."
root=$(pwd -P)
src="$root/publish/linux"
exe=Teachers-report
icon=teachers-report
[[ -f "$src/$exe" && -f "$src/$exe.dll" && -f "$src/libcoreclr.so" ]] || fail "Не найдена автономная сборка в publish/linux. Запусти скрипт из корня проекта."
[[ -f "$root/Assets/$icon.png" && -f "$root/$exe.csproj" ]] || fail "Проверь каталог проекта и иконку."
version=$(sed -n 's|.*<Version>\([^<]*\)</Version>.*|\1|p' "$root/$exe.csproj")
[[ $version =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || fail "Проверь Version в csproj."
name="$exe-$version-linux-x86_64.AppImage"
work=$(mktemp -d /tmp/teachers-report.XXXXXXXX)
trap 'rm -rf -- "$work"' EXIT
app="$work/Teachers-report.AppDir"
mkdir -p "$app/usr/bin" "$app/usr/share/applications" "$app/usr/share/icons/hicolor/512x512/apps"
cp -R "$src/." "$app/usr/bin/"
chmod 755 "$app/usr/bin/$exe"
find "$app/usr/bin" -type f -iname '*.pdb' -delete
install -m 644 "$root/Assets/$icon.png" "$app/$icon.png"
cp "$app/$icon.png" "$app/usr/share/icons/hicolor/512x512/apps/"
ln -s "$icon.png" "$app/.DirIcon"
cat > "$app/AppRun" <<'RUN'
#!/bin/sh
set -eu
base=$(dirname "$(readlink -f "$0")")
exec "$base/usr/bin/Teachers-report" "$@"
RUN
chmod 755 "$app/AppRun"
cat > "$app/$icon.desktop" <<'DESKTOP'
[Desktop Entry]
Type=Application
Name=Отчёт преподавателя
Comment=Семестровые отчёты об успеваемости
Exec=Teachers-report
Icon=teachers-report
Categories=Education;
Terminal=false
DESKTOP
cp "$app/$icon.desktop" "$app/usr/share/applications/"
if command -v desktop-file-validate >/dev/null; then
    desktop-file-validate "$app/$icon.desktop"
fi
mkdir -p "$app/usr/share/licenses/Teachers-report"
for f in LICENSE Assets/Fonts/LICENSE; do
    if [[ -f "$root/$f" ]]; then
        install -Dm644 "$root/$f" "$app/usr/share/licenses/Teachers-report/$f"
    fi
done
cd "$work"
export ARCH=x86_64 VERSION="$version"
if command -v appimagetool >/dev/null; then
    appimagetool "$app" "$work/$name"
else
    url=https://github.com/AppImage/appimagetool/releases/download/continuous/appimagetool-x86_64.AppImage
    if command -v curl >/dev/null; then
        curl -fL --retry 2 -o tool "$url"
    elif command -v wget >/dev/null; then
        wget -O tool "$url"
    else
        fail "Установи curl или wget в Debian."
    fi
    chmod 755 tool
    ./tool --appimage-extract >/dev/null
    ./squashfs-root/AppRun "$app" "$work/$name"
    mv squashfs-root tool-extracted
fi
[[ -s $name ]] || fail "Результат сборки пуст."
chmod 755 "$name"
./"$name" --appimage-extract >/dev/null
test -x squashfs-root/usr/bin/Teachers-report
cmp "$src/$exe.dll" squashfs-root/usr/bin/Teachers-report.dll
install -m 755 "$name" "$root/publish/$name"
printf 'Готово: %s\n' "$root/publish/$name"
sha256sum "$root/publish/$name"
