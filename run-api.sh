#!/usr/bin/env bash
# Arranca la API usando .NET SDK 7+ (prioriza ~/.dotnet y Portal/.dotnet sobre un dotnet viejo en PATH).
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORTAL_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
API_PROJECT="$SCRIPT_DIR/src/Portal.API/Portal.API.csproj"

prepend_if_sdk_ok() {
  local root="$1"
  [[ -x "$root/dotnet" ]] || return 1
  local v
  v="$("$root/dotnet" --version 2>/dev/null || true)"
  [[ "$v" == 7.* ]] || [[ "$v" == 8.* ]] || [[ "$v" == 9.* ]] || [[ "$v" == 10.* ]] || return 1
  export DOTNET_ROOT="$root"
  export PATH="$root:$PATH"
  echo "Usando .NET SDK $v desde $root" >&2
  return 0
}

if prepend_if_sdk_ok "$HOME/.dotnet"; then
  :
elif prepend_if_sdk_ok "$PORTAL_ROOT/.dotnet"; then
  :
elif command -v dotnet >/dev/null 2>&1; then
  v="$(dotnet --version 2>/dev/null || true)"
  if [[ "$v" == 7.* ]] || [[ "$v" == 8.* ]] || [[ "$v" == 9.* ]] || [[ "$v" == 10.* ]]; then
    echo "Usando .NET SDK $v del PATH" >&2
  else
    echo "Tu 'dotnet' en PATH es $v; este proyecto requiere SDK 7 o superior (.NET 7)." >&2
    echo "Instala en tu usuario (sin sudo):" >&2
    echo "  curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 7.0 --install-dir \"\$HOME/.dotnet\"" >&2
    echo "Y añade a ~/.zprofile:" >&2
    echo "  export DOTNET_ROOT=\"\$HOME/.dotnet\"; export PATH=\"\$HOME/.dotnet:\$PATH\"" >&2
    exit 1
  fi
else
  echo "No se encontró 'dotnet'. Instala .NET 7 SDK: https://dotnet.microsoft.com/download/dotnet/7.0" >&2
  exit 1
fi

exec dotnet run --project "$API_PROJECT" "$@"
